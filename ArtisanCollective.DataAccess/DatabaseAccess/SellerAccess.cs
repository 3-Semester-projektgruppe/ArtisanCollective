

using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace ArtisanCollective.DataAccess.DatabaseAccess

{
    public class SellerAccess : ISellerAccess
    {
       
        private readonly string? connectionString;

        public SellerAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString"); 
        }

        public Seller GetSellerByID(int id)
        {
            throw new NotImplementedException();
        }

        public bool InsertSellerToDatabase(Seller sellerToInsert)
        {
            int numRowsInserted = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand cmdInsertSeller = connection.CreateCommand())
                {
                    cmdInsertSeller.CommandText =
                        "INSERT INTO Sellers(firstName, lastName, phoneNO, email, address, zipcode, city) VALUES(@firstName, @lastName, @phoneNO, @email, @address, @zipcode, @city); SELECT CAST(SCOPE_IDENTITY() AS INT)";
                    cmdInsertSeller.Parameters.AddWithValue("firstName", sellerToInsert.FirstName);
                    cmdInsertSeller.Parameters.AddWithValue("lastName", sellerToInsert.LastName);
                    cmdInsertSeller.Parameters.AddWithValue("phoneNO", sellerToInsert.PhoneNO);
                    cmdInsertSeller.Parameters.AddWithValue("email", sellerToInsert.Email);
                    cmdInsertSeller.Parameters.AddWithValue("address", sellerToInsert.Address);
                    cmdInsertSeller.Parameters.AddWithValue("zipcode", sellerToInsert.Zipcode);
                    cmdInsertSeller.Parameters.AddWithValue("city", sellerToInsert.City);
                    int newID = (int)cmdInsertSeller.ExecuteScalar();


                }
            }

            return (numRowsInserted == 1);
        }

       

        Seller ISellerAccess.GetSellerByID(int id) //????
        {
            throw new NotImplementedException();
        }
    }
}