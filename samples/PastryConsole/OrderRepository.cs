using MySqlConnector;

namespace PastryConsole;

public class OrderRepository(string connectionString)
{
    // Egy rendelés és a tételei egyetlen tranzakcióban.
    // quantities: termékazonosító → darabszám. A customerId null, ha a vevő nem törzsvevő.
    public long PlaceOrder(int? customerId, int employeeId, Dictionary<int, int> quantities)
    {
        using MySqlConnection connection = new(connectionString);
        connection.Open();

        // Ha a metódus a Commit előtt ér véget (kivétellel), a using visszavonja a tranzakciót.
        using MySqlTransaction transaction = connection.BeginTransaction();

        // 1. A rendelés fejléce. Minden parancsnak meg kell adni, melyik tranzakcióhoz tartozik.
        using MySqlCommand orderCommand = connection.CreateCommand();
        orderCommand.Transaction = transaction;
        orderCommand.CommandText = """
            INSERT INTO orders (customer_id, employee_id, ordered_at)
            VALUES (@customerId, @employeeId, @orderedAt);
            """;
        orderCommand.Parameters.AddWithValue("@customerId", customerId ?? (object)DBNull.Value);
        orderCommand.Parameters.AddWithValue("@employeeId", employeeId);
        orderCommand.Parameters.AddWithValue("@orderedAt", DateTime.Now);
        orderCommand.ExecuteNonQuery();

        // Az AUTO_INCREMENT által adott azonosító: a tételekhez kell.
        long orderId = orderCommand.LastInsertedId;

        // 2. A tételek. Az ár a products táblából jön, nem a hívótól.
        foreach ((int productId, int quantity) in quantities)
        {
            using MySqlCommand itemCommand = connection.CreateCommand();
            itemCommand.Transaction = transaction;
            itemCommand.CommandText = """
                INSERT INTO order_items (order_id, product_id, quantity, unit_price)
                SELECT @orderId, id, @quantity, price
                FROM products
                WHERE id = @productId AND is_available = TRUE;
                """;
            itemCommand.Parameters.AddWithValue("@orderId", orderId);
            itemCommand.Parameters.AddWithValue("@quantity", quantity);
            itemCommand.Parameters.AddWithValue("@productId", productId);

            // Nulla beszúrt sor: nincs ilyen termék, vagy most nem kapható.
            if (itemCommand.ExecuteNonQuery() == 0)
            {
                throw new InvalidOperationException($"A(z) {productId}. termék nem kapható.");
            }
        }

        // 3. Csak akkor véglegesítünk, ha minden tétel bekerült.
        transaction.Commit();
        return orderId;
    }
}
