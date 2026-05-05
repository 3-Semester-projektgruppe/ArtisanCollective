using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class OrderAccess : IOrderAccess
{
    private readonly string _getAllSql = "SELECT OrderID, ProductID, CustomerNO, Price  FROM Orders";
    private readonly string _getByIdSql = "SELECT OrderID, ProductID, CustomerNO, Price FROM Orders WHERE orderID = @orderId";
    //private readonly string _insertSql = "INSERT INTO Orders(OrderID, ProductID, CustomerNO, Price) VALUES(@orderID, @productNo, @customerNo, @price); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _insertSql = "INSERT INTO Orders(ProductID, CustomerNO, Price) VALUES(@productNo, @customerNo, @price); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _insertOrderlineSql = "INSERT INTO Orderlines(OrderID, ProductID, Quantity) VALUES (@OrderID, @ProductID, @Quantity)"; //#TODO Halvtfærdig
    private readonly string _deleteSql = "DELETE FROM Orders WHERE orderId = @orderId";
    private readonly string? connectionString;
    public OrderAccess(IConfiguration inConfig)
    {
        connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
    }
    
    public int CreateOrder(Order orderToInsert)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlCommand cmdInsertOrder = new SqlCommand(_insertSql, connection);
            SqlCommand cmdInsertOrderlines = new SqlCommand(_insertOrderlineSql, connection);
            
            //cmdInsertOrder.Parameters.AddWithValue("@orderId", orderToInsert.OrderId);
            cmdInsertOrder.Parameters.AddWithValue("@productNo", orderToInsert.ProductNO);
            cmdInsertOrder.Parameters.AddWithValue("@customerNo", orderToInsert.CustomerNO);
            cmdInsertOrder.Parameters.AddWithValue("@price", orderToInsert.Price);

            //Prepare Orderlines
            cmdInsertOrderlines.Parameters.AddWithValue("@ProductID", orderToInsert.OrderLine.ProductNO);
            cmdInsertOrderlines.Parameters.AddWithValue("@Quantity", orderToInsert.OrderLine.Quantity);

            try
            {
                int insertedDbGeneratedKey = (int)cmdInsertOrder.ExecuteScalar();
                orderToInsert.OrderId = insertedDbGeneratedKey;
                cmdInsertOrderlines.Parameters.AddWithValue("@OrderID", insertedDbGeneratedKey);
                cmdInsertOrderlines.ExecuteNonQuery();
                return insertedDbGeneratedKey;
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to insert Order", exc);
            }
        }
    }
    
    public bool DeleteOrderById(int OrderId)
    {
        throw new NotImplementedException();
    }
    public IEnumerable<Order>? getAllOrders()
    {
        List<Order> orders = new List<Order>();
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdGetAll = new SqlCommand(_getAllSql, connection);
        try
        {
            SqlDataReader orderReader = cmdGetAll.ExecuteReader();
            while (orderReader.Read())
            {
                orders.Add(GetOrdersFromReader(orderReader));
            }

            return orders;

        }
        catch (Exception exc)
        {
            throw new Exception("Exception while trying to get all Orders", exc);
        }
    }
    private Order GetOrdersFromReader(SqlDataReader orderReader)
    {
        return new Order
        {
            OrderId = (int)orderReader["orderID"],
            ProductNO = (int)orderReader["productID"],
            CustomerNO = (int)orderReader["customerNo"],
            Price = (decimal)orderReader["price"]
        };
    }
}