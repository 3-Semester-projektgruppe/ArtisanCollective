using ArtisanCollective.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    public class CustomerAccess : ICustomerAccess
    {
        private readonly string connectionString;

        private readonly string _getAllCustomersSql = "SELECT CustomerID, Email, PhoneNO, CustomerAddress, Zipcode, City FROM Customers";
        private readonly string _getCustomerByIDSql = "SELECT CustomerID, Email, PhoneNO, CustomerAddress, Zipcode, City FROM Customers WHERE CustomerID = @CustomerID";
        public CustomerAccess(IConfiguration inConfig)
        {
            connectionString = inConfig.GetConnectionString("ConnectMsSqlString");
        }
        public IEnumerable<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand cmdGetAllCustomers = new SqlCommand(_getAllCustomersSql, connection);
            try
            {
                SqlDataReader customerReader = cmdGetAllCustomers.ExecuteReader();
                while (customerReader.Read())
                {
                    customers.Add(GetCustomerFromReader(customerReader));
                }

                return customers;
            }
            catch (Exception exc)
            {
                throw new Exception("Exception while trying to get all Customers", exc);
            }
        }

        public Customer GetCustomerByID(int CustomerID)
        {
            Customer customerToReturn = null;
            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();
            SqlCommand cmdGetCustomerByID = new SqlCommand(_getCustomerByIDSql, connection);
            try
            {
                SqlDataReader customerReader = cmdGetCustomerByID.ExecuteReader();
                while (customerReader.Read())
                {
                    customerToReturn = GetCustomerFromReader(customerReader);
                }

                return customerToReturn;
            }
            catch (Exception exc)
            {
                throw new Exception("Exception while trying to get all Customers", exc);
            }
        }

        private Customer GetCustomerFromReader(SqlDataReader customerReader)
        {
            return new Customer
            {
                CustomerID = (int)customerReader["CustomerID"],
                Email = (string)customerReader["Email"],
                PhoneNO = (string)customerReader["PhoneNO"],
                Address = (string)customerReader["CustomerAddress"],
                Zipcode = (string)customerReader["Zipcode"],
                City = (string)customerReader["City"]
            };
        }
    }
}
