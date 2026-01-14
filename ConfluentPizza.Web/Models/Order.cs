namespace ConfluentPizza.Web.Models;

public class Order
{
    public string Sauce { get; set; } = string.Empty;
    public string Cheese { get; set; } = string.Empty;
    public string MainTopping { get; set; } = string.Empty;
    public List<string> SelectedExtraToppings { get; set; } = new();
}
