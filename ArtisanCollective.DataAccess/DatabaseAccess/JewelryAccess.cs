using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess;

public class JewelryAccess : IJewelryAccess
{
    
    private readonly string _getAllSql = @"
    SELECT j.jewelryId, j.title, j.description, j.category, j.material, 
           j.colour, j.size, j.jewelryQuantity, 
           (SELECT TOP 1 price FROM JewelryPrice WHERE FKjewelryId = j.jewelryId ORDER BY date DESC) AS price
    FROM Jewelry j";
    //Slettet imageurl

    private readonly string _getByIdSql = @"
    SELECT j.jewelryId, j.title, j.description, j.category, j.material, 
           j.colour, j.size, j.jewelryQuantity, 
           (SELECT TOP 1 price FROM JewelryPrice WHERE FKjewelryId = j.jewelryId ORDER BY date DESC) AS price
    FROM Jewelry j WHERE j.jewelryId = @jewelryId";
    //SLettet imageurl
    private readonly string _insertSql = "INSERT INTO Jewelry(title, description, category, material, colour, size, jewelryQuantity) VALUES(@title, @description, @category, @material, @colour, @size, @jewelryQuantity); SELECT CAST(SCOPE_IDENTITY() AS INT)";
    private readonly string _updateSql = "UPDATE Jewelry SET title = @title, description = @description, category = @category, material = @material, colour = @colour, size = @size, jewelryQuantity = @jewelryQuantity WHERE jewelryId = @jewelryId";
    private readonly string _deleteSql = "DELETE FROM Jewelry WHERE jewelryId = @jewelryId";

    private readonly string? connectionString;

    public JewelryAccess(IConfiguration inConfig)
    {
        connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
    }

    public IEnumerable<Jewelry>? getAllJewelries()
    {
        List<Jewelry> jewelries = new List<Jewelry>();
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdGetAll = new SqlCommand(_getAllSql, connection);
        try
        {
            SqlDataReader jewelryReader = cmdGetAll.ExecuteReader();
            while (jewelryReader.Read())
            {
                jewelries.Add(GetJeweleryFromReader(jewelryReader));
            }

            return jewelries;

        }
        catch (Exception exc)
        {
            throw new Exception("Exception while trying to get all jewelries", exc);
        }
    }
    

    public Jewelry? GetJewelryById(int jewelryId)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        SqlCommand cmdGetById = new SqlCommand(_getByIdSql, connection);
        cmdGetById.Parameters.AddWithValue("@jewelryId", jewelryId);
        try
        { 
            SqlDataReader jewelryReader = cmdGetById.ExecuteReader();
            if (jewelryReader.Read())
            {
                return GetJeweleryFromReader(jewelryReader);
            }
            return null;


        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to get jewelry with id '{jewelryId}'", exc);
        }
    }

    public int CreateJewelry(Jewelry jewelryToAdd)
    {
        throw new NotImplementedException();
    }

    public bool UpdateJewelry(Jewelry jewelryToUpdate)
    {
        throw new NotImplementedException();
    }

    public bool DeleteJewelryById(int jewelryId)
    {
        throw new NotImplementedException();
    }
    public bool ReduceStock(int jewelryId, int quantity)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string sql = "UPDATE Jewelry SET jewelryQuantity = CAST(jewelryQuantity AS INT) - @quantity WHERE jewelryId = @jewelryId AND CAST(jewelryQuantity AS INT) >= @quantity";
    
        SqlCommand cmdReduce = new SqlCommand(sql, connection);
        cmdReduce.Parameters.AddWithValue("@jewelryId", jewelryId);
        cmdReduce.Parameters.AddWithValue("@quantity", quantity);

        try
        {
            int rowsAffected = cmdReduce.ExecuteNonQuery();
            return rowsAffected > 0;
        }
        catch (Exception exc)
        {
            throw new Exception($"Exception while trying to reduce stock for jewelry with id '{jewelryId}'", exc);
        }
    }
    private Jewelry GetJeweleryFromReader(SqlDataReader jewelryReader)
    {
        return new Jewelry(
            (int)jewelryReader["jewelryId"],
            (string)jewelryReader["title"],
            (string)jewelryReader["description"],
            (string)jewelryReader["category"],
            (string)jewelryReader["material"],
            (string)jewelryReader["colour"],
            "",
            (string)jewelryReader["size"],
            (string)jewelryReader["jewelryQuantity"]
            
        )
        {
            Price = jewelryReader["price"] == DBNull.Value ? 0 : (decimal)jewelryReader["price"],
            //ImageUrl = jewelryReader["imageUrl"] == DBNull.Value ? "" : (string)jewelryReader["imageUrl"]
        };
    }
}