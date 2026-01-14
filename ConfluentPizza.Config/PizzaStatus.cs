using System.ComponentModel;

namespace ConfluentPizza.Config;
public enum PizzaStatus
{
    [Description("Oops! Unknown status")]
    Else = 0,
    [Description("Your order is delayed, bear with us!")]
    Stuck = 50,
    [Description("Order received and being prepared")]
    OrderPlaced = 100,
    [Description("We are checking your order")]
    Pending = 150,
    [Description("Your pizza is in the oven")]
    PizzaAssembled = 200,
    [Description("Your pizza is out for delivery")]
    PizzaBaked = 300,
    [Description("Oops! Unknown order")]
    Unknown = 410,
    [Description("Oops! Something went wrong, we will refund your order")]
    SomethingWrong = 430,
    [Description("Order has been cancelled")]
    Cancelled = 499,
    [Description("Your pizza was delivered")]
    Delivered = 999
}
