using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;
using System.Data.SqlClient;

namespace BankApp_ConsoleApp.DataAccessLayer
{
    internal class CustomerDal : IDataAccess<Customer>
    {
        public void Connection(Action<SqlConnection> action)
        {
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=BankAppDb;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                action(connection);
                connection.Close();
            }
        }

        public void DeleteData(int id)
        {
            Connection(connection =>
            {
                string query = "DELETE FROM Customers WHERE CustomerId = @CustomerId";
                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", id);
                    command.ExecuteNonQuery();
                }
            });
        }

        public Customer GetData(string mail, int password, int customerId )
        {
            Customer customer = new Customer();
            Connection( connection =>
            {
                string query = "SELECT * FROM Customers WHERE Mail = @Mail AND Password = @Password";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Mail", mail);
                    command.Parameters.AddWithValue("@Password", password);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            customer.CustomerName = reader["Name"].ToString();
                            customer.CustomerSurname = reader["Surname"].ToString();
                            customer.CustomerMail = reader["Mail"].ToString();
                            customer.CustomerPassword = reader["Password"].ToString();
                        }
                    }
                }
            });
            return customer;
        }

        public Customer GetMail(string mail)
        {
            Customer customer = new Customer
            {
                CustomerMail = ""
            };
            Connection(connection =>
            {
                string query = "SELECT * FROM Customers WHERE Mail = @Mail";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Mail", mail);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer.CustomerMail = reader["Mail"].ToString();
                        }
                    }
                }
            });
            return customer;
        }

        public void AddData(Customer customer)
        {
            Connection(connection =>
            {
                string query = "INSERT INTO Customers ( Name, Surname, Mail, Password) " +
                               "VALUES ( @Name, @Surname, @Mail, @Password)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", customer.CustomerName);
                    command.Parameters.AddWithValue("@Surname", customer.CustomerSurname);
                    command.Parameters.AddWithValue("@Mail", customer.CustomerMail);
                    command.Parameters.AddWithValue("@Password", customer.CustomerPassword);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void UpdateData(Customer customer)
        {
            Connection(connection =>
            {
                string query = "UPDATE Customers SET Name = @Name, Surname = @Surname, Mail = @Mail, Password = @Password " +
                               "WHERE CustomerId = @CustomerId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", customer.CustomerName);
                    command.Parameters.AddWithValue("@Surname", customer.CustomerSurname);
                    command.Parameters.AddWithValue("@Mail", customer.CustomerMail);
                    command.Parameters.AddWithValue("@Password", customer.CustomerPassword);
                    command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                    command.ExecuteNonQuery();
                }
            });
        }

        public Customer GetWIban(string iban)
        {
            throw new NotImplementedException();
        }
    }
}
