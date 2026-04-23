using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class PersonPhoneNoAccess : IPersonPhoneNOAccess
    {
        private readonly string _insertSql = "INSERT INTO PersonPhoneNOs(phoneNO) VALUES (@phoneNO); SELECT CAST(scope_identity() AS int";
        private readonly string _selectSingleSql = "SELECT phoneNO, FKPersonID FROM PersonPhoneNOs WHERE id = @personId";
        
        private readonly string? connectionString;
        public PersonPhoneNoAccess(IConfiguration inConfig) 
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
        }
        public int CreatePersonPhoneNO(PersonPhoneNO personPhoneNOToAdd)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand cmdInsertPhoneNO = new SqlCommand(_insertSql, connection);
            cmdInsertPhoneNO.Parameters.AddWithValue("phoneNO", personPhoneNOToAdd.PhoneNO);
            try
            {
                int insertedDBGenerateKey = (int)cmdInsertPhoneNO.ExecuteScalar();
                personPhoneNOToAdd.PersonId = insertedDBGenerateKey;
                return insertedDBGenerateKey;
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to insert an phone number", exc);
            }
        }

        public bool DeletePersonPhoneNO(int targetId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<PersonPhoneNO>? GetPersonPhoneNOAll()
        {
            throw new NotImplementedException();
        }

        public PersonPhoneNO? GetPersonPhoneNOById(int targetId)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmdGetPhoneNO = new SqlCommand(_selectSingleSql, connection);
            cmdGetPhoneNO.Parameters.AddWithValue("@personId", targetId);

            try
            {
                SqlDataReader phoneNOReader = cmdGetPhoneNO.ExecuteReader();

                if (phoneNOReader.Read())
                {
                    return GetPersonPhoneNOFromReader(phoneNOReader);
                }
                else
                {
                    return null;
                }
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to find phone number with id '{targetId}", exc);
            }
        }


        public bool UpdatePersonPhoneNO(PersonPhoneNO personPhoneNOToUpdate)
        {
            throw new NotImplementedException();
        }
        private PersonPhoneNO GetPersonPhoneNOFromReader(SqlDataReader phoneNOReader)
        {
            PersonPhoneNO personPhoneNO = new PersonPhoneNO();
            personPhoneNO.PersonId = (int)phoneNOReader["FKPersonId"];
            personPhoneNO.PhoneNO = (string)phoneNOReader["phoneNO"];
            return personPhoneNO;
        }
    }
}
