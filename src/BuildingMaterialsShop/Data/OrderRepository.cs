using Microsoft.Data.SqlClient;
using ShopApp.Models;

namespace ShopApp.Data;

public static class OrderRepository
{
    private const string SelectSql = """
        SELECT o.OrderID, o.OrderNumber, o.OrderDate, o.DeliveryDate,
               o.PickupPointID,
               pp.PostalCode + N', ' + pp.Address AS PickupAddress,
               o.UserID, u.FullName, o.ReceiveCode,
               o.StatusID, st.StatusName,
               ISNULL((
                   SELECT STRING_AGG(p.Article + N' × ' + CAST(oi.Quantity AS nvarchar(10)), N'; ')
                   FROM OrderItems oi
                   JOIN Products p ON p.ProductID = oi.ProductID
                   WHERE oi.OrderID = o.OrderID
               ), N'') AS ItemsDisplay
        FROM Orders o
        JOIN PickupPoints pp ON pp.PickupPointID = o.PickupPointID
        JOIN Users u ON u.UserID = o.UserID
        JOIN OrderStatuses st ON st.StatusID = o.StatusID
        """;

    public static List<Order> GetAll()
    {
        var orders = new List<Order>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(SelectSql + " ORDER BY o.OrderNumber;", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            orders.Add(Map(reader));
        }

        return orders;
    }

    public static Order? GetById(int orderId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(SelectSql + " WHERE o.OrderID = @id;", connection);
        command.Parameters.AddWithValue("@id", orderId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public static List<OrderItem> GetItems(int orderId)
    {
        const string sql = """
            SELECT oi.OrderItemID, oi.OrderID, oi.ProductID, p.Article, p.Name, p.Price, oi.Quantity
            FROM OrderItems oi
            JOIN Products p ON p.ProductID = oi.ProductID
            WHERE oi.OrderID = @id
            ORDER BY oi.OrderItemID;
            """;

        var items = new List<OrderItem>();
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", orderId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new OrderItem
            {
                OrderItemID = reader.GetInt32(0),
                OrderID = reader.GetInt32(1),
                ProductID = reader.GetInt32(2),
                Article = reader.GetString(3),
                ProductName = reader.GetString(4),
                Price = reader.GetDecimal(5),
                Quantity = reader.GetInt32(6)
            });
        }

        return items;
    }

    public static int GetNextNumber()
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("SELECT ISNULL(MAX(OrderNumber), 0) + 1 FROM Orders;", connection);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public static void Save(Order order, IEnumerable<OrderItem> items)
    {
        using var connection = Database.CreateConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            if (order.OrderID == 0)
            {
                using var numberCommand = new SqlCommand(
                    "SELECT ISNULL(MAX(OrderNumber), 0) + 1 FROM Orders;", connection, transaction);
                order.OrderNumber = Convert.ToInt32(numberCommand.ExecuteScalar());

                const string insertSql = """
                    INSERT INTO Orders (OrderNumber, OrderDate, DeliveryDate, PickupPointID, UserID, ReceiveCode, StatusID)
                    OUTPUT INSERTED.OrderID
                    VALUES (@number, @orderDate, @deliveryDate, @pickupPointId, @userId, @receiveCode, @statusId);
                    """;
                using var insertCommand = new SqlCommand(insertSql, connection, transaction);
                AddOrderParameters(insertCommand, order);
                order.OrderID = Convert.ToInt32(insertCommand.ExecuteScalar());
            }
            else
            {
                const string updateSql = """
                    UPDATE Orders SET
                        OrderDate = @orderDate,
                        DeliveryDate = @deliveryDate,
                        PickupPointID = @pickupPointId,
                        UserID = @userId,
                        ReceiveCode = @receiveCode,
                        StatusID = @statusId
                    WHERE OrderID = @id;
                    """;
                using var updateCommand = new SqlCommand(updateSql, connection, transaction);
                AddOrderParameters(updateCommand, order);
                updateCommand.Parameters.AddWithValue("@id", order.OrderID);
                updateCommand.ExecuteNonQuery();
            }

            using (var deleteCommand = new SqlCommand(
                       "DELETE FROM OrderItems WHERE OrderID = @id;", connection, transaction))
            {
                deleteCommand.Parameters.AddWithValue("@id", order.OrderID);
                deleteCommand.ExecuteNonQuery();
            }

            foreach (var item in items)
            {
                using var itemCommand = new SqlCommand(
                    "INSERT INTO OrderItems (OrderID, ProductID, Quantity) VALUES (@orderId, @productId, @quantity);",
                    connection, transaction);
                itemCommand.Parameters.AddWithValue("@orderId", order.OrderID);
                itemCommand.Parameters.AddWithValue("@productId", item.ProductID);
                itemCommand.Parameters.AddWithValue("@quantity", item.Quantity);
                itemCommand.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static void Delete(int orderId)
    {
        using var connection = Database.CreateConnection();
        using var command = new SqlCommand("DELETE FROM Orders WHERE OrderID = @id;", connection);
        command.Parameters.AddWithValue("@id", orderId);
        command.ExecuteNonQuery();
    }

    private static void AddOrderParameters(SqlCommand command, Order order)
    {
        command.Parameters.AddWithValue("@number", order.OrderNumber);
        command.Parameters.AddWithValue("@orderDate", order.OrderDate.Date);
        command.Parameters.AddWithValue("@deliveryDate", order.DeliveryDate.Date);
        command.Parameters.AddWithValue("@pickupPointId", order.PickupPointID);
        command.Parameters.AddWithValue("@userId", order.UserID);
        command.Parameters.AddWithValue("@receiveCode", order.ReceiveCode);
        command.Parameters.AddWithValue("@statusId", order.StatusID);
    }

    private static Order Map(SqlDataReader reader)
    {
        return new Order
        {
            OrderID = reader.GetInt32(0),
            OrderNumber = reader.GetInt32(1),
            OrderDate = reader.GetDateTime(2),
            DeliveryDate = reader.GetDateTime(3),
            PickupPointID = reader.GetInt32(4),
            PickupAddress = reader.GetString(5),
            UserID = reader.GetInt32(6),
            CustomerName = reader.GetString(7),
            ReceiveCode = reader.GetString(8),
            StatusID = reader.GetInt32(9),
            StatusName = reader.GetString(10).Trim(),
            ItemsDisplay = reader.GetString(11)
        };
    }
}
