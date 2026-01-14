using Confluent.Kafka;
using ConfluentPizza.Web.Filter;
using ConfluentPizza.Models;
using ConfluentPizza.Config;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages()
    .AddMvcOptions(op =>
    {
        op.Filters.Add(new BasicAuthFilter());
    });
builder.Services.AddSession();
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();

// Configure Kafka producer
var producerConfig = new ProducerConfig
{
    ClientId = $"{Kafka.ClientIds.Webapp}_{Environment.MachineName}"
};
producerConfig.ApplyConfig();

builder.Services.AddSingleton<ProducerConfig>(producerConfig);
builder.Services.AddSingleton(sp =>
{
    var config = sp.GetRequiredService<ProducerConfig>();
    return new ProducerBuilder<Guid, OrderStatusModel>(config).SetKeySerializer(new GuidSerializer())
        .SetValueSerializer(new JsonSerializer<OrderStatusModel>()).Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
