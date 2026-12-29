using System.Text;
using MySqlConnector;
using PastryConsole;

Console.OutputEncoding = Encoding.UTF8;

// Jelszó nélküli root: csak a saját gépeden, tanuláshoz.
string connectionString =
    "Server=localhost;Port=3306;Database=pastry_shop;User ID=root;Password=;";

ProductRepository products = new(connectionString);
OrderRepository orders = new(connectionString);

try
{
    Console.WriteLine($"Termékek száma: {products.Count()}");

    foreach (Product product in products.GetByMinimumPrice(1290))
    {
        string weight = product.WeightG is null ? "–" : $"{product.WeightG} g";
        Console.WriteLine($"{product.Name,-20} {product.Price,6} Ft {weight,8}");
    }

    Console.WriteLine(products.UpdatePrice(5, 790) ? "Az ár módosult." : "Nincs ilyen termék.");

    long orderId = orders.PlaceOrder(5, 6, new() { [5] = 2, [24] = 1 });
    Console.WriteLine($"Az új rendelés száma: {orderId}");

    // A 26. termék most nem kapható: ebből a rendelésből semmi nem kerülhet be.
    orders.PlaceOrder(5, 6, new() { [1] = 1, [26] = 3 });
}
// A legszűkebb eset elöl: a saját szabályunk, aztán a nem futó szerver, végül minden más.
catch (InvalidOperationException ex)
{
    Console.WriteLine($"A rendelés nem sikerült: {ex.Message}");
}
catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.UnableToConnectToHost)
{
    Console.WriteLine("Az adatbázis nem érhető el. Fut a MariaDB szolgáltatás?");
}
catch (MySqlException ex)
{
    Console.WriteLine($"Adatbázishiba ({ex.Number}): {ex.Message}");
}
