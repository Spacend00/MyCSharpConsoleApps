using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;
using System.Data.SqlClient;

namespace BankApp_ConsoleApp.DataAccessLayer
{
    internal class AccountDal : IDataAccess<Account>
    {
        public void AddData(Account account)
        {
            Connection(connection =>
            {
                string query = "INSERT INTO Accounts (CustomerId, IBAN, Balance) VALUES (@CustomerId, @IBAN, @Balance)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", account.CustomerId);
                    command.Parameters.AddWithValue("@IBAN", account.IBAN);
                    command.Parameters.AddWithValue("@Balance", account.Balance);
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
            throw new NotImplementedException();
        }

        public Account GetData(string mail, int password, int customerId)
        {
            Account account = new Account
            {
                AccountId = 0,
                CustomerId = customerId,
                IBAN = "",
                Balance = 0.0m
            };
            Connection(connection =>
            {
                string query = "SELECT * FROM Accounts WHERE CustomerId = @CustomerId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            account.AccountId = Convert.ToInt32(reader["AccountId"]);
                            account.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            account.IBAN = reader["IBAN"].ToString();
                            account.Balance = Convert.ToDecimal(reader["Balance"]);
                        }
                    }
                }
            });
            return account;
        }

        public Account GetWIban(string iban)
        {
            Account account = new Account
            {
                AccountId = 0,
                CustomerId = 0,
                IBAN = "",
                Balance = 0.0m
            };
            Connection(connection =>
            {
                string query = "SELECT * FROM Accounts WHERE IBAN = @IBAN";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IBAN", iban);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            account.AccountId = Convert.ToInt32(reader["AccountId"]);
                            account.CustomerId = Convert.ToInt32(reader["CustomerId"]);
                            account.IBAN = reader["IBAN"].ToString();
                            account.Balance = Convert.ToDecimal(reader["Balance"]);
                        }
                    }
                }
            });
            return account;
        }

        public Account GetMail(string mail)
        {
            throw new NotImplementedException();
        }

        public void UpdateData(Account account)
        {
            Connection(connection =>
            {
                string query = "UPDATE Accounts SET Balance = @Balance WHERE AccountId = @AccountId";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Balance", account.Balance);
                    command.Parameters.AddWithValue("@AccountId", account.AccountId);
                    command.ExecuteNonQuery();
                }
            });
        }
    }
}
