using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class ProductAccess : IProductAccess
{
    private readonly string _getAllSql = "SELECT productID, productName, price, quantity  FROM Products";
    private readonly string _getByIdSql = "SELECT productID, productName, price, quantity FROM Products WHERE productID = @productID";
    private readonly string _insertSql = "INSERT INTO Products(productName, price, quantity) VALUES(@productName, @price, @quantity); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _updateSql = "UPDATE Products SET price = @price, quantity = @quantity WHERE productID = @productID";
    private readonly string _deleteSql = "DELETE FROM Products WHERE productID = @productID";

    private readonly string? connectionString;

    public ProductAccess(IConfiguration inConfig)
    {
        connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
    }

    public IEnumerable<Product>? getAllProducts()
    {
        List<Product> products = new List<Product>();
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdGetAll = new SqlCommand(_getAllSql, connection);
        try
        {
            SqlDataReader prodcutReader = cmdGetAll.ExecuteReader();
            while (prodcutReader.Read())
            {
                products.Add(GetProductsFromReader(prodcutReader));
            }

            return products;

        }
        catch (Exception exc)
        {
            throw new Exception("Exception while trying to get all products", exc);
        }
    }
    
    public Product? GetProductById(int productId)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdGetById = new SqlCommand(_getByIdSql, connection);
        cmdGetById.Parameters.AddWithValue("@productID", productId);
        try
        { 
            SqlDataReader productReader = cmdGetById.ExecuteReader();
            if (productReader.Read())
            {
                return GetProductsFromReader(productReader);
            }
            return null;


        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to get Product with id '{productId}'", exc);
        }
    }

    public int CreateProduct(Product productToInsert)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        if (productToInsert.Quantity <= 0 || productToInsert.Price <= 0) 
            throw new Exception("Ugyldigt produkt");
        connection.Open();
        SqlCommand cmdInsertProduct = new SqlCommand(_insertSql, connection);
        cmdInsertProduct.Parameters.AddWithValue("productName", productToInsert.ProductName);
        cmdInsertProduct.Parameters.AddWithValue("price", productToInsert.Price);
        cmdInsertProduct.Parameters.AddWithValue("quantity", productToInsert.Quantity);
        try
        {
            int insertedDbGeneratedKey = (int)cmdInsertProduct.ExecuteScalar();
            productToInsert.ProductID = insertedDbGeneratedKey;
            return insertedDbGeneratedKey;
        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to insert a Product", exc);
        }
    }
    
    public bool UpdateProduct(Product productToUpdate)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        if (productToUpdate.Price <= 0 || productToUpdate.Quantity <= 0) 
            throw new Exception("Ugyldigt produkt");
        connection.Open();
        SqlCommand cmdUpdateProduct = new SqlCommand(_updateSql, connection);
        cmdUpdateProduct.Parameters.AddWithValue("@productID", productToUpdate.ProductID);
        cmdUpdateProduct.Parameters.AddWithValue("productName", productToUpdate.ProductName);
        cmdUpdateProduct.Parameters.AddWithValue("price", productToUpdate.Price);
        cmdUpdateProduct.Parameters.AddWithValue("quantity", productToUpdate.Quantity);
        try
        {
            int rowsAffected = cmdUpdateProduct.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to update", exc);
        }
    }

    public bool DeleteProductById(int productId)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdDeleteProduct = new SqlCommand(_deleteSql, connection);
        cmdDeleteProduct.Parameters.AddWithValue("@productID", productId);
        try
        {
            int rowsAffected = cmdDeleteProduct.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception exc)
        {
            Console.WriteLine("Exception while trying to delete", exc);
        }

        return false; 
    }
    public bool ReduceStock(int productId, int quantity)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string sql = "UPDATE Products SET quantity = quantity - @quantity WHERE productID = @productID AND quantity >= @quantity AND @quantity > 0";
        SqlCommand cmdReduce = new SqlCommand(sql, connection);
        cmdReduce.Parameters.AddWithValue("@productID", productId);
        cmdReduce.Parameters.AddWithValue("@quantity", quantity);

        try
        {
            int rowsAffected = cmdReduce.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to reduce stock for jewelry with id '{productId}'", exc);
        }
    }
    public bool CheckStock(int productId, int quantity)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string sql = "SELECT quantity FROM Products WHERE productID = @productID AND quantity >= @quantity";
    
        SqlCommand cmdCheckStock = new SqlCommand(sql, connection);
        cmdCheckStock.Parameters.AddWithValue("@productID", productId);
        cmdCheckStock.Parameters.AddWithValue("@quantity", quantity);

        try
        {
            var result = cmdCheckStock.ExecuteScalar();
            return result != null;
        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to check stock for product with id '{productId}'", exc);
        }
    }
     private Product GetProductsFromReader(SqlDataReader reader)
    {
        return new Product(
           (int)reader["ProductID"],
            (string)reader["productName"],
            (decimal)reader["price"],
            (int)reader["quantity"]
            
        );
    }
}
