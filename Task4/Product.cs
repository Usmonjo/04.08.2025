public class Product
{
    private string name;
    private double price;
    private int quantity;

    public Product(string Name, double Price, int Quantity)
    {
        name = Name;
        price = Price;
        quantity = Quantity;

    }
    public void PrintProduct()
    {
        System.Console.WriteLine($"Name : {name} \n Price : {price} \n Quantity : {quantity}");
    }
}