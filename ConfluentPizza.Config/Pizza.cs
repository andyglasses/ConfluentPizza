namespace ConfluentPizza.Config;
public static class Pizza
{
    public static class Sauce
    {
        public const string Tomato = "Tomato";
        public const string OrganicTomato = "Organic tomato";
        public const string Pesto = "Pesto";
        public const string Marinara = "Marinara";
        public const string Buffalo = "Buffalo";
        public const string Hummus = "Hummus";

        public static List<string> All => [Tomato, OrganicTomato, Pesto, Marinara, Buffalo, Hummus];
    }

    public static class Cheese
    {
        public const string Mozzarella = "Mozzarella";
        public const string Provolone = "Provolone";
        public const string Cheddar = "Cheddar";
        public const string Ricotta = "Ricotta";
        public const string Gouda = "Gouda";
        public const string Gruyere = "Gruyere";

        public static List<string> All => [Mozzarella, Provolone, Cheddar, Ricotta, Gouda, Gruyere];
    }

    public static class MainTopping
    {
        public const string Pepperoni = "Pepperoni";
        public const string Sausage = "Sausage";
        public const string Chicken = "Chicken";
        public const string Pork = "Pork";
        public const string MincedMeat = "Minced meat";
        public const string VeganMeat = "Vegan meat";

        public static List<string> All => [Pepperoni, Sausage, Chicken, Pork, MincedMeat, VeganMeat];
    }

    public static class ExtraToppings
    {
        public const string Mushroom = "Mushroom";
        public const string Onion = "Onion";
        public const string Egg = "Egg";
        public const string Ham = "Ham";
        public const string BlackOlives = "Black olives";
        public const string GreenPepper = "Green pepper";
        public const string FreshGarlic = "Fresh garlic";

        public static List<string> All => [Mushroom, Onion, Egg, Ham, BlackOlives, GreenPepper, FreshGarlic];
    }
}
