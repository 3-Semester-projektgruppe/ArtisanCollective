

using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ArtisanCollective.DataAccess.DatabaseAccess

{
    public class SellerAccess : IPersonAccess<Seller>
    {
        //https://learncsharpmastery.com/generic-interfaces/

        private readonly string? connectionString;

        public SellerAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString"); 
        }

        //public Seller GetSellerByID(int id)
        //{
        //    throw new NotImplementedException();
        //}

        Seller IPersonAccess<Seller>.GetPersonById(int id)
        {
            throw new NotImplementedException();
        }

        public bool CreatePerson(Seller sellerToInsert)
        {
            int numRowsInserted = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand cmdInsertSeller = connection.CreateCommand())
                {
                    cmdInsertSeller.CommandText =
                        "INSERT INTO Sellers(firstName, lastName, phoneNO, email,hasCvr, cvr,streetname, propertyNO, FKzipcodeCityID) VALUES(@firstName, @lastName, @phoneNO, @email, @hasCvr, @cvr, @streetname, @propertyNO, @FKzipcodeCityID ); SELECT CAST(SCOPE_IDENTITY() AS INT)";
                    cmdInsertSeller.Parameters.AddWithValue("firstName", sellerToInsert.FirstName);
                    cmdInsertSeller.Parameters.AddWithValue("lastName", sellerToInsert.LastName);
                    cmdInsertSeller.Parameters.AddWithValue("phoneNO", sellerToInsert.PhoneNO);
                    cmdInsertSeller.Parameters.AddWithValue("email", sellerToInsert.Email);
                    cmdInsertSeller.Parameters.AddWithValue("hasCvr", sellerToInsert.HasCVR);
                    cmdInsertSeller.Parameters.AddWithValue("cvr", sellerToInsert.CVR);
                    cmdInsertSeller.Parameters.AddWithValue("streetname", sellerToInsert.StreetName);
                    cmdInsertSeller.Parameters.AddWithValue("propertyNO", sellerToInsert.PropertyNO);
                    cmdInsertSeller.Parameters.AddWithValue("FKzipcodeCityID", sellerToInsert.ZipcodeCity);
                    int newID = (int)cmdInsertSeller.ExecuteScalar();
                    if (newID > 0)
                    {
                        sellerToInsert.ID = newID;
                        numRowsInserted = 1;
                    }
                }
            }

            return (numRowsInserted == 1);
        }

     

       
    }
}