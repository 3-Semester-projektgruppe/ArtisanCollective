using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class PersonEmailAccess : IPersonEmailsAccess
    {
        private readonly string? connectionString;

        public PersonEmailAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
        }
        public bool CreatePersonEmail(PersonEmail personEmailToAdd)
        {
            int numRowsInserted = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand cmdInsertEmail = connection.CreateCommand())
                {
                    //cmdInsertEmail.CommandText = "INSERT INTO PersonEmails(Email) VALUES(@email); SELECT CAST(scope_identity() AS int";
                    //cmdInsertEmail.Parameters.AddWithValue("email", personEmailToAdd.Email);
                    //try
                    //{
                    //    int insertedDbGeneratedKey = (int)cmdInsertEmail.ExecuteScalar();
                    //    int newID = insertedDbGeneratedKey;
                    //    return insertedDbGeneratedKey;
                    //}
                    //catch (Exception exc)
                    //{
                    //    throw new Exception($"Exception while trying to insert an Email", exc);
                    //}

                    cmdInsertEmail.CommandText = "INSERT INTO PersonEmails(Email) VALUES(@email)";
                    cmdInsertEmail.Parameters.AddWithValue("email", personEmailToAdd.Email);
                    int newID = (int)cmdInsertEmail.ExecuteScalar();
                    if (newID > 0)
                    {
                        personEmailToAdd.PersonId = newID;
                        numRowsInserted = 1;
                    }
                }
                return (numRowsInserted == 1);

            }
        }

        public bool DeletePersonEmailById(int targetId)
        {
            throw new NotImplementedException();
        }

        public PersonEmailAccess? GetPersonEmailById(int targetId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PersonEmailAccess>? GetPersonEmailsAll()
        {
            throw new NotImplementedException();
        }

        public bool UpdatePersonEmail(PersonEmailAccess personEmailToUpdate)
        {
            throw new NotImplementedException();
        }
    }
}