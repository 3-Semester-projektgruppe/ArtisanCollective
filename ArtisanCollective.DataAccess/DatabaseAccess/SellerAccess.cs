using ArtisanCollective.DataAccess.DatabaseAccess;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace ArtisanCollective.Tests
{
    internal class SellerAccess : ISellerAccess
    {
        private readonly string? _connectionString;

        public SellerAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString;

        }
        public int InsertSellerToDatabase(Seller sellerToInsert)
        {
            int numRowsInserted = 0;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand cmdInsertSeller = connection.CreateCommand())
                {
                    cmdInsertSeller.CommandText = "INSERT INTO Sellers(firstName, lastName, phoneNO, email, address, zipcode, city) VALUES(@firstName, @lastName, @phoneNO, @email, @address, @zipcode, @city); SELECT CAST(SCOPE_IDENTITY() AS INT)";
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
            return 1;//(numRowsInserted == 1);
        }
        public bool DeleteSellerById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Seller>? GetAllSellers()
        {
            throw new NotImplementedException();
        }

        public Seller? GetSellerByEmail(string targetUsername)
        {
            throw new NotImplementedException();
        }

        public Seller? GetSellerById(int targetId)
        {
            throw new NotImplementedException();
        }


        public bool UpdateSeller(Seller sellerToUpdate)
        {
            throw new NotImplementedException();
        }

        
    }
}