using Microsoft.Data.SqlClient;
using System.Data;
using ConfluentPizza.Config;
using ConfluentPizza.Models;

namespace ConfluentPizza.Data;
public class Database(string connectionString)
{
    public void CreateCustomerTable()
    {
        ExecuteCommand(
            $"""
             IF  NOT EXISTS (SELECT * FROM sys.objects 
             WHERE object_id = OBJECT_ID(N'dbo.{StateStore.Delivery.CustomersTable.TableName}') AND type in (N'U'))
             BEGIN
             CREATE TABLE {StateStore.Delivery.CustomersTable.TableName} ( order_id uniqueidentifier PRIMARY KEY, timestamp datetime, customer_id uniqueidentifier)
             END
             """);
    }
    public void CreateOrderTable()
    {
       ExecuteCommand($"""
                        IF  NOT EXISTS (SELECT * FROM sys.objects 
                        WHERE object_id = OBJECT_ID(N'dbo.{StateStore.Orders.OrdersTable.TableName}') AND type in (N'U'))
                        BEGIN
                        CREATE TABLE {StateStore.Orders.OrdersTable.TableName} ( order_id uniqueidentifier PRIMARY KEY, timestamp datetime, username nvarchar(64), customer_id uniqueidentifier, status INTEGER, sauce varchar(64), cheese varchar(64), topping varchar(64), extras varchar(256))
                        END
                        """);
    }

    public void CreateStatusTable()
    {
        ExecuteCommand($"""
                         IF  NOT EXISTS (SELECT * FROM sys.objects 
                         WHERE object_id = OBJECT_ID(N'dbo.{StateStore.Orders.StatusTable.TableName}') AND type in (N'U'))
                         BEGIN
                         CREATE TABLE {StateStore.Orders.StatusTable.TableName} ( order_id uniqueidentifier PRIMARY KEY, timestamp datetime, status INTEGER )
                         END
                         """);
    }

    public List<StatusModel> CheckStatusStuck()
    {
        var query = $"SELECT * FROM {StateStore.Orders.StatusTable.TableName} WHERE timestamp < @timeFrom AND status NOT IN ({string.Join(",", StateStore.Orders.StatusCompleted)})";
        var param = new SqlParameter[] { new ("@timeFrom", DateTime.UtcNow.AddMinutes(-StateStore.Orders.StatusInvalidTimeoutMinutes)) };
        var table = ExecuteQuery(query, param);
        var returnVal = new List<StatusModel>();
        foreach (DataRow row in table.Rows)
        {
            var id = Guid.Parse(row["order_id"].ToString() ?? "");
            var timestamp = DateTime.Parse(row["timestamp"].ToString() ?? "");
            var status = int.Parse(row["status"].ToString() ?? "");
            returnVal.Add(new StatusModel(id, timestamp, (PizzaStatus)status));
        }

        return returnVal;
    }
    public void DeleteStuckStatus(Guid orderId)
    {
        ExecuteCommand($"DELETE FROM {StateStore.Orders.StatusTable.TableName} WHERE order_id=@orderId", [new SqlParameter("@orderId", orderId)]);
    }

    public void DeletePastTimestamp(string tableName, int hours = 1, string fieldName = "timestamp")
    {
        ExecuteCommand($"DELETE FROM {tableName} WHERE {fieldName} < @cutOff",
            [new SqlParameter("@cutOff", DateTime.UtcNow.AddHours(-hours))]);
    }

    public CustomerModel? GetCustomerForOrderId(Guid orderId)
    {
        var dataTable =
            ExecuteQuery(
                $"SELECT * FROM {StateStore.Delivery.CustomersTable.TableName} WHERE order_id = @OrderId",
                [new SqlParameter("@OrderId", orderId)]);

        if (dataTable.Rows.Count == 0)
        {
            return null;
        }
        
        var row = dataTable.Rows[0];
        return new CustomerModel(
            Guid.Parse(row["order_id"].ToString() ?? ""),
            DateTime.Parse(row["timestamp"].ToString() ?? ""),
            Guid.Parse(row["customer_id"].ToString() ?? ""));
    }

    public OrderModel? GetOrderById(Guid orderId, Guid? customerId = null)
    {
        var whereClause = "order_id = @OrderId";
        var param = new List<SqlParameter> { new ("@OrderId", orderId) };
        if (customerId != null)
        {
            whereClause += " AND customer_id = @CustomerId";
            param.Add(new SqlParameter("@CustomerId", customerId));
        }
        var query = $"SELECT * FROM {StateStore.Orders.OrdersTable.TableName} WHERE {whereClause}";
        var dataTable = ExecuteQuery(query, param.ToArray());

        if (dataTable.Rows.Count == 0)
        {
            return null;
        }
        var row = dataTable.Rows[0];
     
        return new OrderModel(
            Guid.Parse(row["order_id"].ToString() ?? ""),
            DateTime.Parse(row["timestamp"].ToString() ?? ""),
            row["username"].ToString() ?? "",
            Guid.Parse(row["customer_id"].ToString() ?? ""),
            (PizzaStatus)int.Parse(row["status"].ToString() ?? ""),
            row["sauce"].ToString() ?? "",
            row["cheese"].ToString() ?? "",
            row["topping"].ToString() ?? "",
            (row["extras"].ToString() ?? "").Split(',').ToList());
    }

    public List<OrderModel> GetOrdersByCustomerId(Guid customerId)
    {
        var query = $"SELECT * FROM {StateStore.Orders.OrdersTable.TableName} WHERE customer_id = @CustomerId";
        var dataTable = ExecuteQuery(query, [new SqlParameter("@CustomerId", customerId)]);
        var returnVal = new List<OrderModel>();
        foreach (DataRow row in dataTable.Rows)
        {
            returnVal.Add(new OrderModel(
                Guid.Parse(row["order_id"].ToString() ?? ""),
                DateTime.Parse(row["timestamp"].ToString() ?? ""),
                row["username"].ToString() ?? "",
                Guid.Parse(row["customer_id"].ToString() ?? ""),
                (PizzaStatus)int.Parse(row["status"].ToString() ?? ""),
                row["sauce"].ToString() ?? "",
                row["cheese"].ToString() ?? "",
                row["topping"].ToString() ?? "",
                (row["extras"].ToString() ?? "").Split(',').ToList()));
        }
        return returnVal;
    }

    public void UpdateOrderStatus(Guid orderId, PizzaStatus status)
    {
        ExecuteCommand($"Update {StateStore.Orders.OrdersTable.TableName} SET status = @status WHERE order_id = @orderId", [
            new SqlParameter("@status", (int)status),
            new SqlParameter("@orderId", orderId)
        ]);
    }

    public void UpsertStatus(Guid orderId, PizzaStatus status)
    {
        ExecuteCommand($"""
                         MERGE INTO {StateStore.Orders.StatusTable.TableName} AS target
                                    USING (VALUES (@orderId, @timestamp, @status)) AS source (order_id, timestamp, status)
                                    ON target.order_Id = source.order_id
                                    WHEN MATCHED THEN
                                        UPDATE SET timestamp = source.timestamp, status = source.status
                                    WHEN NOT MATCHED THEN
                                        INSERT (order_id, timestamp, status)
                                        VALUES (source.order_id, source.timestamp, source.status);
                        """,
        [
            new SqlParameter("@orderId", orderId), 
            new SqlParameter("@timestamp", DateTime.UtcNow),
            new SqlParameter("@status", (int)status)
        ]);
    }

    public void UpdateCustomer(Guid orderId, Guid customerId)
    {
        ExecuteCommand(
            $"""
            UPDATE {StateStore.Delivery.CustomersTable.TableName} 
            SET timestamp = @timestamp, 
                customer_id = @customerId 
            WHERE order_id = @orderId
            """,
            [
                new SqlParameter("@timestamp", DateTime.UtcNow),
                new SqlParameter("@customerId", customerId),
                new SqlParameter("@orderId", orderId)
            ]);
    }

    public void AddCustomer(Guid orderId, Guid customerId)
    {
        ExecuteCommand(
            $"""
            INSERT INTO {StateStore.Delivery.CustomersTable.TableName} (order_id, timestamp, customer_id) 
            VALUES (@orderId, @timestamp, @customerId)
            """,
            [
                new SqlParameter("@orderId", orderId),
                new SqlParameter("@timestamp", DateTime.UtcNow),
                new SqlParameter("@customerId", customerId)
            ]);
    }

    public void AddOrder(OrderModel order)
    {
        ExecuteCommand(
            $"""
             INSERT INTO {StateStore.Orders.OrdersTable.TableName} (
                 order_id,
                 timestamp, 
                 username, 
                 customer_id, 
                 status, 
                 sauce, 
                 cheese, 
                 topping, 
                 extras
             ) VALUES (
                 @OrderId,
                 @Timestamp,
                 @Username,
                 @CustomerId,
                 @Status,
                 @Sauce,
                 @Cheese,
                 @Topping,
                 @Extras
             )
             """,
            [
                new SqlParameter("@OrderId", order.OrderId),
                new SqlParameter("@Timestamp", order.Timestamp),
                new SqlParameter("@Username", order.Username),
                new SqlParameter("@CustomerId", order.CustomerId),
                new SqlParameter("@Status", order.Status),
                new SqlParameter("@Sauce", order.Sauce),
                new SqlParameter("@Cheese", order.Cheese),
                new SqlParameter("@Topping", order.Topping),
                new SqlParameter("@Extras", string.Join(",", order.ExtraToppings))
            ]
            );
    }


    private void ExecuteCommand(string query, SqlParameter[]? param = null)
    {
        using SqlConnection connection = new (connectionString);
        SqlCommand command = new (query, connection);
        if (param != null)
        {
            foreach (var parameter in param)
            {
                command.Parameters.Add(parameter);
            }
        }
        connection.Open();
        command.ExecuteNonQuery();
    }

    private DataTable ExecuteQuery(string query, SqlParameter[] param)
    {
        using SqlConnection connection = new (connectionString);
        SqlCommand command = new (query, connection);
        foreach (var parameter in param)
        {
            command.Parameters.Add(parameter);
        }
        connection.Open();
        using SqlDataAdapter adapter = new (command);
        DataTable dataTable = new ();
        adapter.Fill(dataTable);
        return dataTable;
    }
}
