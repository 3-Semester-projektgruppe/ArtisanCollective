using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class PersonEmailAccess : IPersonEmailsAccess
    {
        private readonly string _insertSql = "INSERT INTO PersonEmails(Email) VALUES(@email); SELECT CAST(scope_identity() AS int";
        private readonly string _selectSingleSql = "SELECT Email, FKPersonID FROM PersonEmails WHERE FKPersonid = Id";

        private readonly string? connectionString;

        public PersonEmailAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
        }
        public int CreatePersonEmail(PersonEmail personEmailToAdd)
        {
            // int numRowsInserted = 0;
            using SqlConnection connection = new SqlConnection(connectionString);

            connection.Open();
            SqlCommand cmdInsertEmail = new SqlCommand(_insertSql, connection);

;
            cmdInsertEmail.Parameters.AddWithValue("email", personEmailToAdd.Email);
            try
            {
                int insertedDbGeneratedKey = (int)cmdInsertEmail.ExecuteScalar();
                personEmailToAdd.PersonId = insertedDbGeneratedKey;
                return insertedDbGeneratedKey;
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to insert an Email", exc);
            }

            //cmdInsertEmail.CommandText = "INSERT INTO PersonEmails(Email) VALUES(@email)";
            //cmdInsertEmail.Parameters.AddWithValue("email", personEmailToAdd.Email);
            //int newID = (int)cmdInsertEmail.ExecuteScalar();
            //if (newID > 0)
            //{
            //    personEmailToAdd.PersonId = newID;
            //    numRowsInserted = 1;
            //}

            // return (numRowsInserted == 1);


        }

        public bool DeletePersonEmailById(int targetId)
        {
            throw new NotImplementedException();
        }

        public PersonEmail? GetPersonEmailById(int targetId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmdGetPersonEmailByID = new SqlCommand(_selectSingleSql, connection);
            cmdGetPersonEmailByID.Parameters.AddWithValue("@Id", targetId);
            try
            {
                SqlDataReader PersonEmailReader = cmdGetPersonEmailByID.ExecuteReader();

                if (PersonEmailReader.Read())
                {
                    return GetPersonEmailFromReader(PersonEmailReader);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to find zipcode and city with id '{targetId}", exc);
            }
        }

        public IEnumerable<PersonEmail>? GetPersonEmailsAll()
        {
            throw new NotImplementedException();
        }

        public bool UpdatePersonEmail(PersonEmail personEmailToUpdate)
        {
            throw new NotImplementedException();
        }
        private PersonEmail GetPersonEmailFromReader(SqlDataReader zipcodeCityReader)
        {
            PersonEmail personEmail = new();

            personEmail.PersonId = (int)zipcodeCityReader["FKPersonID"];
            personEmail.Email = (string)zipcodeCityReader["Email"];
            
            return personEmail;
        }
    }
}