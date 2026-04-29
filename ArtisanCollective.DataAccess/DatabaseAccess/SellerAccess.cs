

using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ArtisanCollective.DataAccess.DatabaseAccess

{
    public class SellerAccess : PersonAccessBase, ISellerAccess //IPersonAccess<Product>
    {
        //https://learncsharpmastery.com/generic-interfaces/

        private readonly string _insertSql = "INSERT INTO Sellers(firstName, lastName, phoneNO, email,hasCvr, cvr,streetname, propertyNO, FKzipcodeCityID) VALUES(@firstName, @lastName, @phoneNO, @email, @hasCvr, @cvr, @streetname, @propertyNO, @FKzipcodeCityID ); SELECT CAST(SCOPE_IDENTITY() AS INT)";
        private readonly string _GetSellerByIDSql = "SELECT * FROM Sellers Where PersonID = id"; //#TODO

   

        public SellerAccess(IConfiguration inConfig) : base(inConfig) { }

   


        public Product GetSellerByID(int targetId)
        {
            Product seller = (Product)base.GetPersonByID(targetId, new Product());
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmdGetPersonByID = new SqlCommand(_GetSellerByIDSql, connection);
            cmdGetPersonByID.Parameters.AddWithValue("@Id", targetId);
            try
            {
                SqlDataReader PersonReader = cmdGetPersonByID.ExecuteReader();
                return SellerFromReader(PersonReader, seller);

            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to find email with id '{targetId}", exc);
            }
        }

        private Product SellerFromReader(SqlDataReader SellerReader, Product sellerToReturn)
        {
            sellerToReturn.HasCVR = (bool)SellerReader["HasCVR"];
            if (sellerToReturn.HasCVR)
            {
                sellerToReturn.CVR = (string)SellerReader["CVRNumber"];
            }
            return sellerToReturn;

        }
   
        public int CreatePerson(Product sellerToInsert)
        {
           using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmdInsertSeller = new SqlCommand(_insertSql, connection);
                
                    //#TODO
                    
                       
                    cmdInsertSeller.Parameters.AddWithValue("firstName", sellerToInsert.FirstName);
                    cmdInsertSeller.Parameters.AddWithValue("lastName", sellerToInsert.LastName);
                    cmdInsertSeller.Parameters.AddWithValue("phoneNO", sellerToInsert.PhoneNO);
                    cmdInsertSeller.Parameters.AddWithValue("email", sellerToInsert.Email);
                    cmdInsertSeller.Parameters.AddWithValue("hasCvr", sellerToInsert.HasCVR);
                    cmdInsertSeller.Parameters.AddWithValue("cvr", sellerToInsert.CVR);
                    cmdInsertSeller.Parameters.AddWithValue("streetname", sellerToInsert.StreetName);
                    cmdInsertSeller.Parameters.AddWithValue("propertyNO", sellerToInsert.PropertyNO);
                    cmdInsertSeller.Parameters.AddWithValue("FKzipcodeCityID", sellerToInsert.ZipcodeCity);
                try
                {
                    int insertedDbGeneratedKey = (int)cmdInsertSeller.ExecuteScalar();
                    sellerToInsert.ID = insertedDbGeneratedKey;
                    return insertedDbGeneratedKey;
                }
                catch (Exception exc)
                {
                    throw new Exception($"Exception while trying to insert a Product", exc);
                }
                
                
                }
            }

            
        

     

       
    }
}