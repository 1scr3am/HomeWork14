public class Vegetable
{
    protected double BasePrice;
    public Vegetable(double basePrice)
    {
        BasePrice = basePrice;
    }
    public virtual double GetPrice()
    {
        return BasePrice;
    }
    public virtual string GetInfo()
    {
        return "Vegetable - Price: " + GetPrice();
    }
}

public class Carrot : Vegetable
{
    public Carrot(double basePrice) : base(basePrice) { }
    public override string GetInfo()
    {
        return "Carrot - Price: " + GetPrice();
    }
}

public class Tomato : Vegetable
{
    public Tomato(double basePrice) : base(basePrice) { }
    public override string GetInfo()
    {
        return "Tomato - Price: " + GetPrice();
    }
}

public class Potato : Vegetable
{
    private double Count;
    public Potato(double basePrice, double count) : base(basePrice)
    {
        Count = count;
    }
    public override double GetPrice()
    {
        return BasePrice * Count;
    }
    public override string GetInfo()
    {
        return "Potato - " + Count + " kg, Price: " + GetPrice();
    }
}

public class Cucumber : Vegetable
{
    private double Count;
    public Cucumber(double basePrice, double count) : base(basePrice)
    {
        Count = count;
    }
    public override double GetPrice()
    {
        return BasePrice * Count;
    }
    public override string GetInfo()
    {
        return "Cucumber - " + Count + " kg, Price: " + GetPrice();
    }
}

public class Shop
{
    private List<Vegetable> products = new List<Vegetable>();
    public void AddProduct(Vegetable product)
    {
        products.Add(product);
    }
    public void ShowAllProducts()
    {
        double total = 0;

        Console.WriteLine("------ Receipt -----");

        foreach (var product in products)
        {
            Console.WriteLine(product.GetInfo());
            total += product.GetPrice();
        }

        Console.WriteLine("Total price: " + total);
    }
}
class Program
{
    static void Main()
    {
        Shop _shop = new Shop();

        _shop.AddProduct(new Carrot(10));
        _shop.AddProduct(new Tomato(15));
        _shop.AddProduct(new Potato(20, 3));
        _shop.AddProduct(new Cucumber(25, 2));

        _shop.ShowAllProducts();
    }
}