using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class OrderAccess : IOrder
{
    /*
     * public int? OrderNO { get; set; }
       public int? ProductNO { get; set; }
       public int? CustomerNO { get; set; }
       public double? Price { get; set; }
     */
    
    private readonly string _getAllSql = "SELECT orderId, productNo, customerNo, price,  FROM Orders";
    private readonly string _getByIdSql = "SELECT orderId, productNo, customerNo, price, FROM Orders WHERE orderNo = @orderId";
    private readonly string _insertSql = "INSERT INTO Orders(orderNo, productNo, customerNo, price) VALUES(@orderId, @productNo, @customerNo, @price); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _deleteSql = "DELETE FROM Orders WHERE orderId = @orderId";
    private readonly string? connectionString;
    public OrderAccess(IConfiguration inConfig)
    {
        connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
    }
   /* public IEnumerable<OrderAccess>? getAllOrders()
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
        throw new NotImplementedException();
    }
    */ 
    public int CreateOrder(Order orderToInsert)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            SqlCommand cmdInsertSeller = new SqlCommand(_insertSql, connection);
            
            cmdInsertSeller.Parameters.AddWithValue("orderId", orderToInsert.OrderId);
            cmdInsertSeller.Parameters.AddWithValue("productNo", orderToInsert.ProductNo);
            cmdInsertSeller.Parameters.AddWithValue("customerNo", orderToInsert.CustomerNo);
            cmdInsertSeller.Parameters.AddWithValue("price", orderToInsert.Price);
            try
            {
                int insertedDbGeneratedKey = (int)cmdInsertSeller.ExecuteScalar();
                orderToInsert.OrderId = insertedDbGeneratedKey;
                return insertedDbGeneratedKey;
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to insert a Seller", exc);
            }
        }
    }
    
    public bool DeleteOrderById(int OrderId)
    {
        throw new NotImplementedException();
    }
}