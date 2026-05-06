using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class OrderAccess : IOrderAccess
{
    private readonly string _getAllSql = "SELECT OrderID, DateOfOrder, CustomerNO, Email, PhoneNO, CustomerAddress, Zipcode, City FROM Orders INNER JOIN Customers on Orders.CustomerNO = Customers.CustomerID";
    private readonly string _getOrderByIdSql = "SELECT OrderID, DateOfOrder, CustomerNO, Email, PhoneNO, CustomerAddress, Zipcode, City FROM Orders INNER JOIN Customers on Orders.CustomerNO = Customers.CustomerID AND orderID = @orderId";
    //private readonly string _getOrderlinesFromOrderIDSql = "SELECT orderID, quantity, productID From Orderlines WHERE orderID = @orderID";
    private readonly string _getOrderlinesFromOrderIDSql = "SELECT orderID, Orderlines.quantity, Orderlines.productID, " +
                                                           "Products.productName, Products.price FROM Orderlines " +
                                                           "INNER JOIN Products ON Orderlines.productID = Products.productID AND Orderlines.orderID = @OrderID";
    //private readonly string _insertSql = "INSERT INTO Orders(OrderID, ProductID, CustomerNO, Price) VALUES(@orderID, @productNo, @customerNo, @price); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _insertSql = "INSERT INTO Orders(CustomerNO, DateOfOrder) VALUES(@customerNo, @DateOfOrder); SELECT CAST(SCOPE_IDENTITY() AS INT)";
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
            SqlTransaction transaction = connection.BeginTransaction();
            cmdInsertOrder.Connection = connection;
            cmdInsertOrder.Transaction = transaction;

            //cmdInsertOrder.Parameters.AddWithValue("@orderId", orderToInsert.OrderId);
            //cmdInsertOrder.Parameters.AddWithValue("@productNo", orderToInsert.ProductID);
            cmdInsertOrder.Parameters.AddWithValue("@customerNo", orderToInsert.Customer.CustomerID);
            //cmdInsertOrder.Parameters.AddWithValue("@price", orderToInsert.Price);
            cmdInsertOrder.Parameters.AddWithValue("@DateOfOrder", DateTime.Now);
            try
            {
                int insertedDbGeneratedKey = (int)cmdInsertOrder.ExecuteScalar();
                orderToInsert.OrderId = insertedDbGeneratedKey;
                foreach (OrderLine ol in orderToInsert.OrderLines)
                {
                    SqlCommand cmdInsertOrderlines = new SqlCommand(_insertOrderlineSql, connection);
                    cmdInsertOrderlines.Connection = connection;
                    cmdInsertOrderlines.Transaction = transaction;
                    cmdInsertOrderlines.Parameters.AddWithValue("@OrderID", insertedDbGeneratedKey);
                    cmdInsertOrderlines.Parameters.AddWithValue("@ProductID", ol.Product.ProductID);
                    cmdInsertOrderlines.Parameters.AddWithValue("@Quantity", ol.Quantity);
                    cmdInsertOrderlines.ExecuteNonQuery();
                }
                transaction.Commit();
                return insertedDbGeneratedKey;
            }
            catch (Exception exc)
            {
                transaction.Rollback();
                throw new Exception($"Exception while trying to insert Order", exc);
            }
        }
    }

    public Order? GetOrderByID(int orderID)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            Order orderToReturn = null;
            connection.Open();
            SqlCommand cmdGetOrderByID = new SqlCommand(_getOrderByIdSql, connection);
            cmdGetOrderByID.Parameters.AddWithValue("@orderID", orderID);
            try
            {
                using (SqlDataReader orderReader = cmdGetOrderByID.ExecuteReader())
                {
                    while (orderReader.Read())
                    {
                        orderToReturn = GetOrdersFromReader(orderReader);
                    }
                }            
                return orderToReturn;
            }
            catch (Exception exc) { return null; } 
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

    private IEnumerable<OrderLine> GetOrderLinesByOrderID(int? orderID)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            List<OrderLine> orderLines = null;

            connection.Open();

            SqlCommand cmdGetOrderlinesByOrderID = new SqlCommand(_getOrderlinesFromOrderIDSql, connection);
            cmdGetOrderlinesByOrderID.Parameters.AddWithValue("@orderID", orderID);
            SqlDataReader orderlineReader = cmdGetOrderlinesByOrderID.ExecuteReader();
            orderLines = (List<OrderLine>)GetOrderlinesFromReader(orderlineReader);
            return orderLines;
        }
     }


    private Order GetOrdersFromReader(SqlDataReader orderReader)
    {
        Order orderToReturn = new Order
        {
            OrderId = (int)orderReader["orderID"],
            //CustomerNO = (int)orderReader["customerNO"],
            DateOfOrder = (DateTime)orderReader["DateOfOrder"],
            Customer = new Customer
            {
                CustomerID = (int)orderReader["CustomerNO"],
                Email = (string)orderReader["Email"],
                PhoneNO = (string)orderReader["PhoneNO"],
                Address = (string)orderReader["CustomerAddress"],
                Zipcode = (string)orderReader["Zipcode"],
                City = (string)orderReader["City"]
            }
  
        };
        orderToReturn.OrderLines = (List<OrderLine>)GetOrderLinesByOrderID(orderToReturn.OrderId);
        orderToReturn.Price = CalculateOrderPrice(orderToReturn.OrderLines);
        
        return orderToReturn;
    }

    private decimal CalculateOrderPrice(IEnumerable<OrderLine> orderlines)
    {
        decimal priceToReturn = 0;
        foreach (OrderLine orderline in orderlines)
        {
            priceToReturn += (decimal)orderline.Product.Price;
        }
        return priceToReturn;
    }

    private IEnumerable<OrderLine> GetOrderlinesFromReader(SqlDataReader orderlineReader)
    {
        List<OrderLine> orderLines = new List<OrderLine>();
        
        while (orderlineReader.Read())
        {
            OrderLine tempLine = new OrderLine();
            tempLine.Product = new ProductItem { ProductID = (int)orderlineReader["productID"], ProductName = (string)orderlineReader["productName"],Price = (decimal)orderlineReader["price"] };
            tempLine.Quantity = (int)orderlineReader["quantity"];
            orderLines.Add(tempLine);
            //orderLines.Add(new OrderLine { ProductNO = (int)orderlineReader["productID"], Quantity = (int)orderlineReader["quantity"] });
            
        }
        return orderLines;
    }
}