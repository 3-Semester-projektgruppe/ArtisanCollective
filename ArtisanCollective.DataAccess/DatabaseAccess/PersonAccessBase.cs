using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class PersonAccessBase : IPersonAccess
    {
        private readonly string _InsertPersonSql;
        private readonly string _GetPersonSql = "SELECT * WHERE PersonID = id"; //#TODO udskift * med de faktiske navne
        internal readonly string? connectionString;

        public PersonAccessBase(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
        }
        
        public Person GetPersonByID(int targetId, Person p)
        {
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand cmdGetPersonByID = new SqlCommand(_GetPersonSql, connection);
            cmdGetPersonByID.Parameters.AddWithValue("@Id", targetId);
            try
            {
                SqlDataReader PersonReader = cmdGetPersonByID.ExecuteReader();
                return PersonFromReader(PersonReader, p);
               
            }
            catch (Exception exc)
            {
                throw new Exception($"Exception while trying to find email with id '{targetId}", exc);
            }

        }


        private Person PersonFromReader(SqlDataReader PersonReader, Person personToReturn)
        {
            personToReturn.FirstName = (string)PersonReader["FirstName"];
            personToReturn.LastName = (string)PersonReader["LastName"];
            personToReturn.StreetName = (string)PersonReader["StreetName"];
            personToReturn.ZipcodeCity.ZipCodeCityId = (int)PersonReader["ZipcodeCityID"];
            return personToReturn;
        }
        //#TODO

        public int InsertPerson() { return 0; }

        public int CreatePerson(Person personToAdd)
        {
            throw new NotImplementedException();
        }
    }
}
