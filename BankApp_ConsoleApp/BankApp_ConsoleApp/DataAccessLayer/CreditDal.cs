using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;
using System.Data.SqlClient;

namespace BankApp_ConsoleApp.DataAccessLayer
{
    internal class CreditDal : IDataAccess<Credit>
    {
        public void AddData(Credit data)
        {
            Connection(connection =>
            {
                string query = "INSERT INTO Credits (CustomerId, CreditLimit, CreditDebt, CreditMonthPaid, CreditMonthLimit) VALUES (@CustomerId, @CreditLimit, @CreditDebt, @CreditMonthPaid, @CreditMonthLimit)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", data.CustomerId);
                    command.Parameters.AddWithValue("@CreditLimit", data.CreditLimit);
                    command.Parameters.AddWithValue("@CreditDebt", data.CreditDebt);
                    command.Parameters.AddWithValue("@CreditMonthPaid", data.CreditMonthPaid);
                    command.Parameters.AddWithValue("@CreditMonthLimit", data.CreditMonthLimit);
                    command.ExecuteNonQuery();
                }
            });
        }

        public void Connection(Action<SqlConnection> action)
        {
            string connectionString = @"Data Source=(localDb)\MSSQLLocalDB;Initial Catalog=BankAppDb;Integrated Security=True";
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
                string query = "DELETE FROM Credits WHERE CustomerId = @CustomerId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", id);
                    command.ExecuteNonQuery();
                }
            });
        }

        public Credit GetData(string mail, int password, int customerId)
        {
            Credit credit = new Credit();
            Connection(connection =>
            {
                string query = "SELECT CreditId, CustomerId, CreditLimit, CreditDebt, CreditMonthPaid, CreditMonthLimit FROM Credits WHERE CustomerId = @CustomerId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            credit.CreditId = Convert.ToInt32(reader["CreditId"]);
                            credit.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            credit.CreditLimit = Convert.ToDecimal(reader["CreditLimit"]);
                            credit.CreditDebt = Convert.ToDecimal(reader["CreditDebt"]);
                            credit.CreditMonthPaid = Convert.ToInt32(reader["CreditMonthPaid"]);
                            credit.CreditMonthLimit = Convert.ToInt32(reader["CreditMonthLimit"]);
                        }
                    }
                }
            });
            return credit;
        }

        public Credit GetMail(string mail)
        {
            throw new NotImplementedException();
        }

        public Credit GetWIban(string iban)
        {
            throw new NotImplementedException();
        }

        public void UpdateData(Credit data)
        {
            Connection( connection =>
            {
                string query = "UPDATE Credits SET CustomerId = @CustomerId, CreditLimit = @CreditLimit, CreditDebt = @CreditDebt, CreditMonthPaid = @CreditMonthPaid, CreditMonthLimit = @CreditMonthLimit" +
                " WHERE CreditId = @CreditId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", data.CustomerId);
                    command.Parameters.AddWithValue("@CreditLimit", data.CreditLimit);
                    command.Parameters.AddWithValue("@CreditDebt", data.CreditDebt);
                    command.Parameters.AddWithValue("@CreditId", data.CreditId);
                    command.Parameters.AddWithValue("@CreditMonthPaid", data.CreditMonthPaid);
                    command.Parameters.AddWithValue("@CreditMonthLimit", data.CreditMonthLimit);
                    command.ExecuteNonQuery();
                }
            });
        }
    }
}
