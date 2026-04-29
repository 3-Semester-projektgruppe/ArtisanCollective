namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class Order : IOrder
{
    
    private readonly string _getAllSql = "SELECT orderId, productName, price, quantity,  FROM Product";
    private readonly string _getByIdSql = "SELECT productId, productName, price, quantity, FROM Product WHERE productID = @productID";
    private readonly string _insertSql = "INSERT INTO Product(productName, price, quantity) VALUES(@productName, @price, @quantity,); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _updateSql = "UPDATE Product SET price = @price, quantity = @quantity WHERE productId = @productId";
    private readonly string _deleteSql = "DELETE FROM Product WHERE productId = @productId";
    public IEnumerable<Order>? getAllOrders()
    {
        throw new NotImplementedException();
    }

    public Order? GetOrderById(int OrderId)
    {
        throw new NotImplementedException();
    }

    public int CreateOrder(Order orderToAdd)
    {
        throw new NotImplementedException();
    }

    public bool UpdateOrder(Order orderToUpdate)
    {
        throw new NotImplementedException();
    }

    public bool DeleteOrderById(int OrderId)
    {
        throw new NotImplementedException();
    }
}