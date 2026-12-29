namespace PastryManager;

// A rács közvetlenül ezeket a tulajdonságokat módosítja, ezért van rajtuk set.
public class Product
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public bool IsAvailable { get; set; }
}
