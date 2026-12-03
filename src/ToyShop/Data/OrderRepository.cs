using Microsoft.EntityFrameworkCore;
using ShopApp.Models;

namespace ShopApp.Data;

public static class OrderRepository
{
    public static List<Order> GetAll()
    {
        using var db = Database.CreateContext();

        var rows = (from o in db.Orders.AsNoTracking()
                    join pp in db.PickupPoints on o.PickupPointID equals pp.PickupPointID
                    join u in db.Users on o.UserID equals u.UserID
                    join st in db.OrderStatuses on o.StatusID equals st.StatusID
                    orderby o.OrderNumber
                    select new
                    {
                        o.OrderID,
                        o.OrderNumber,
                        o.OrderDate,
                        o.DeliveryDate,
                        o.PickupPointID,
                        pp.PostalCode,
                        pp.Address,
                        o.UserID,
                        u.FullName,
                        o.ReceiveCode,
                        o.StatusID,
                        st.StatusName
                    }).ToList();

        var itemsDisplay = LoadItemsDisplay(db, rows.Select(r => r.OrderID).ToList());

        return rows.Select(r => new Order
        {
            OrderID = r.OrderID,
            OrderNumber = r.OrderNumber,
            OrderDate = r.OrderDate,
            DeliveryDate = r.DeliveryDate,
            PickupPointID = r.PickupPointID,
            PickupAddress = BuildPickupAddress(r.PostalCode, r.Address),
            UserID = r.UserID,
            CustomerName = r.FullName,
            ReceiveCode = r.ReceiveCode,
            StatusID = r.StatusID,
            StatusName = r.StatusName.Trim(),
            ItemsDisplay = itemsDisplay.GetValueOrDefault(r.OrderID, string.Empty)
        }).ToList();
    }

    public static Order? GetById(int orderId)
    {
        using var db = Database.CreateContext();

        var row = (from o in db.Orders.AsNoTracking()
                   join pp in db.PickupPoints on o.PickupPointID equals pp.PickupPointID
                   join u in db.Users on o.UserID equals u.UserID
                   join st in db.OrderStatuses on o.StatusID equals st.StatusID
                   where o.OrderID == orderId
                   select new
                   {
                       o.OrderID,
                       o.OrderNumber,
                       o.OrderDate,
                       o.DeliveryDate,
                       o.PickupPointID,
                       pp.PostalCode,
                       pp.Address,
                       o.UserID,
                       u.FullName,
                       o.ReceiveCode,
                       o.StatusID,
                       st.StatusName
                   }).FirstOrDefault();

        if (row is null)
        {
            return null;
        }

        var itemsDisplay = LoadItemsDisplay(db, new List<int> { orderId });

        return new Order
        {
            OrderID = row.OrderID,
            OrderNumber = row.OrderNumber,
            OrderDate = row.OrderDate,
            DeliveryDate = row.DeliveryDate,
            PickupPointID = row.PickupPointID,
            PickupAddress = BuildPickupAddress(row.PostalCode, row.Address),
            UserID = row.UserID,
            CustomerName = row.FullName,
            ReceiveCode = row.ReceiveCode,
            StatusID = row.StatusID,
            StatusName = row.StatusName.Trim(),
            ItemsDisplay = itemsDisplay.GetValueOrDefault(orderId, string.Empty)
        };
    }

    public static List<OrderItem> GetItems(int orderId)
    {
        using var db = Database.CreateContext();

        return (from i in db.OrderItems.AsNoTracking()
                join p in db.Products on i.ProductID equals p.ProductID
                where i.OrderID == orderId
                orderby i.OrderItemID
                select new OrderItem
                {
                    OrderItemID = i.OrderItemID,
                    OrderID = i.OrderID,
                    ProductID = i.ProductID,
                    Article = p.Article,
                    ProductName = p.Name,
                    Price = p.Price,
                    Quantity = i.Quantity
                }).ToList();
    }

    public static int GetNextNumber()
    {
        using var db = Database.CreateContext();
        return GetNextNumber(db);
    }

    public static void Save(Order order, IEnumerable<OrderItem> items)
    {
        using var db = Database.CreateContext();
        using var transaction = db.Database.BeginTransaction();

        try
        {
            if (order.OrderID == 0)
            {
                order.OrderNumber = GetNextNumber(db);

                var entity = new Order
                {
                    OrderNumber = order.OrderNumber,
                    OrderDate = order.OrderDate.Date,
                    DeliveryDate = order.DeliveryDate.Date,
                    PickupPointID = order.PickupPointID,
                    UserID = order.UserID,
                    ReceiveCode = order.ReceiveCode,
                    StatusID = order.StatusID
                };

                db.Orders.Add(entity);
                db.SaveChanges();
                order.OrderID = entity.OrderID;
            }
            else
            {
                var entity = db.Orders.FirstOrDefault(o => o.OrderID == order.OrderID)
                    ?? throw new InvalidOperationException("Заказ с указанным кодом не найден.");

                entity.OrderDate = order.OrderDate.Date;
                entity.DeliveryDate = order.DeliveryDate.Date;
                entity.PickupPointID = order.PickupPointID;
                entity.UserID = order.UserID;
                entity.ReceiveCode = order.ReceiveCode;
                entity.StatusID = order.StatusID;

                db.SaveChanges();
            }

            // Состав заказа заменяется целиком, как и в исходной реализации.
            db.OrderItems.Where(i => i.OrderID == order.OrderID).ExecuteDelete();

            var newItems = items.Select(i => new OrderItem
            {
                OrderID = order.OrderID,
                ProductID = i.ProductID,
                Quantity = i.Quantity
            }).ToList();

            db.OrderItems.AddRange(newItems);
            db.SaveChanges();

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
        using var db = Database.CreateContext();

        var entity = db.Orders.FirstOrDefault(o => o.OrderID == orderId);
        if (entity is null)
        {
            return;
        }

        // Позиции удаляются каскадно на стороне SQL Server (ON DELETE CASCADE).
        db.Orders.Remove(entity);
        db.SaveChanges();
    }

    private static int GetNextNumber(ShopDbContext db) =>
        (db.Orders.Max(o => (int?)o.OrderNumber) ?? 0) + 1;

    private static Dictionary<int, string> LoadItemsDisplay(ShopDbContext db, List<int> orderIds)
    {
        if (orderIds.Count == 0)
        {
            return new Dictionary<int, string>();
        }

        var items = (from i in db.OrderItems.AsNoTracking()
                     join p in db.Products on i.ProductID equals p.ProductID
                     where orderIds.Contains(i.OrderID)
                     select new { i.OrderID, i.OrderItemID, p.Article, i.Quantity }).ToList();

        return items
            .GroupBy(i => i.OrderID)
            .ToDictionary(
                g => g.Key,
                g => string.Join("; ", g.OrderBy(i => i.OrderItemID)
                    .Select(i => i.Article + " × " + i.Quantity)));
    }

    private static string BuildPickupAddress(string? postalCode, string address) =>
        string.IsNullOrWhiteSpace(postalCode) ? address : postalCode + ", " + address;
}
