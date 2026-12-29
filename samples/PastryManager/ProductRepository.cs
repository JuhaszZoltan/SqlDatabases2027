using MySqlConnector;

namespace PastryManager;

// Az űrlap ezt az osztályt hívja; SQL csak itt van.
public class ProductRepository(string connectionString)
{
    // Üres keresőszövegre minden terméket visszaad: a LIKE '%%' mindenre illik.
    public List<Product> Search(string namePart)
    {
        List<Product> products = [];

        using MySqlConnection connection = new(connectionString);
        connection.Open();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, name, price, is_available
            FROM products
            WHERE name LIKE CONCAT('%', @namePart, '%')
            ORDER BY name;
            """;
        command.Parameters.AddWithValue("@namePart", namePart);

        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32("id"),
                Name = reader.GetString("name"),
                Price = reader.GetInt32("price"),
                IsAvailable = reader.GetBoolean("is_available")
            });
        }

        return products;
    }

    // Ha az új ár nem pozitív, az adatbázis CHECK-megkötése utasítja el: MySqlException.
    public void Update(Product product)
    {
        using MySqlConnection connection = new(connectionString);
        connection.Open();

        using MySqlCommand command = connection.CreateCommand();
        command.CommandText = """
            UPDATE products
            SET price = @price, is_available = @isAvailable
            WHERE id = @id;
            """;
        command.Parameters.AddWithValue("@price", product.Price);
        command.Parameters.AddWithValue("@isAvailable", product.IsAvailable);
        command.Parameters.AddWithValue("@id", product.Id);
        command.ExecuteNonQuery();
    }
}
