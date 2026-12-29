namespace PastryConsole;

// A products tábla egy sora. Az init miatt a beolvasás után már nem módosítható:
// aki árat akar változtatni, annak a repositoryt kell megkérnie rá.
public class Product
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public int Price { get; init; }

    // A weight_g oszlop NULL is lehet (az italoknál az), ezért int? a típusa.
    public int? WeightG { get; init; }
}
