using MySqlConnector;

namespace PastryConsole;

// Minden SQL, amely a termékekről szól, ebben az osztályban van.
// A program többi része metódusokat hív, és nem tudja, milyen adatbázis van mögöttük.
public class ProductRepository(string connectionString)
{
    // Több sort vár: ExecuteReader.
    public List<Product> GetByMinimumPrice(int minimumPrice)
    {
        List<Product> products = [];

        // Minden metódus új kapcsolatot nyit. A using a metódus végén lezárja,
        // akkor is, ha közben kivétel keletkezett.
        using MySqlConnection connection = new(connectionString);
        connection.Open();

        // Az érték helyén paraméter áll (@minimumPrice), soha nem összefűzött szöveg.
        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, name, price, weight_g
            FROM products
            WHERE price >= @minimumPrice
            ORDER BY price DESC, name;
            """;
        command.Parameters.AddWithValue("@minimumPrice", minimumPrice);

        // A Read() a következő sorra lép, és false-t ad, ha elfogytak.
        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                Price = reader.GetInt32("price"),
                WeightG = reader.IsDBNull(reader.GetOrdinal("weight_g"))
                    ? null
                    : reader.GetInt32("weight_g")
            });
        }

        return products;
    }

    // Egyetlen értéket vár: ExecuteScalar.
    public int Count()
    {
        using MySqlConnection connection = new(connectionString);
        connection.Open();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM products;";

        // Az eredmény object, a COUNT(*) pedig 64 bites szám: át kell alakítani.
        return Convert.ToInt32(command.ExecuteScalar());
    }

    // Módosít: ExecuteNonQuery. A visszaadott szám az érintett sorok száma.
    // False az eredmény, ha nincs ilyen azonosítójú termék.
    public bool UpdatePrice(int id, int newPrice)
    {
        using MySqlConnection connection = new(connectionString);
        connection.Open();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE products SET price = @price WHERE id = @id;";
        command.Parameters.AddWithValue("@price", newPrice);
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery() == 1;
    }
}
