using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class ZipCodeCityAccess : IZipCodeCityAccess
    {
        private readonly string _insertSql = "INSERT INTO ZipcodeCitys)(zipcode, city) VALUES(@zipcode, @city); SELECT CAST(scope_identity() AS int";

        private readonly string? connectionString;

        public ZipCodeCityAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnecMsSqlString");
        }

        public int CreateZipCodeCity(ZipCodeCity zipCodeCityToAdd)
        {
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();
            SqlCommand cmdInsertZipCodeCity = new SqlCommand(_insertSql, connection);

            cmdInsertZipCodeCity.Parameters.AddWithValue("zipcode", zipCodeCityToAdd.ZipCode);
            cmdInsertZipCodeCity.Parameters.AddWithValue("city", zipCodeCityToAdd.City);

            try
            {
                int insertedDbGeneratedKey = (int)cmdInsertZipCodeCity.ExecuteScalar();
                zipCodeCityToAdd.ZipCodeCityId = insertedDbGeneratedKey;
                return insertedDbGeneratedKey;
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to insert a zipcode or a city", exc);
            }
        }

        public bool DeleteZipCodeCity(int targetId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ZipCodeCity>? GetZipCodeCities()
        {
            throw new NotImplementedException();
        }

        public ZipCodeCity? GetZipCodeCityById(int targetId)
        {
            throw new NotImplementedException();
        }

        public bool UpdateZipCodeCity(ZipCodeCity zipCodeCityToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}