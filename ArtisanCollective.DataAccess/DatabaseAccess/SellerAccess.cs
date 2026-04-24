

using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ArtisanCollective.DataAccess.DatabaseAccess

{
    public class SellerAccess : IPersonAccess<Seller>
    {
        //https://learncsharpmastery.com/generic-interfaces/

        private readonly string _insertSql = "INSERT INTO Sellers(firstName, lastName, phoneNO, email,hasCvr, cvr,streetname, propertyNO, FKzipcodeCityID) VALUES(@firstName, @lastName, @phoneNO, @email, @hasCvr, @cvr, @streetname, @propertyNO, @FKzipcodeCityID ); SELECT CAST(SCOPE_IDENTITY() AS INT)";


        private readonly string? connectionString;

        public SellerAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString"); 
        }

        //public Seller GetSellerByID(int id)
        //{
        //    throw new NotImplementedException();
        //}

        public Seller GetPersonById(int id)
        {
            throw new NotImplementedException();
        }
        /*
         * New ZipcodeCityAccess
         * insert ZipcodeCity
         * SellerToInsert.ZipcodeCityID = autogen ID fra ZipcodeCity
         * AutoGen id Person id = Insert person
         * PersonEmail.PersonID = AG id
         * PersonPhoneNo.PersonID = AG id
         * insert PersonEmail && Phone
         * insert resten af seller
         * 
         * 
         * 
         */
        public int CreatePerson(Seller sellerToInsert)
        {
           using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand cmdInsertSeller = new SqlCommand(_insertSql, connection);
                
                    
                       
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
                    throw new Exception($"Exception while trying to insert a Seller", exc);
                }
                
                
                }
            }

            
        

     

       
    }
}