using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.BusinesInterfaces;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;

namespace BankApp_ConsoleApp.Busines
{
    internal class AccountService : IService<Account>
    {
        IDataAccess<Account> _dataAccess;
        public AccountService(IDataAccess<Account> dataAccess)
        {
            _dataAccess = dataAccess;
        }
        public bool Add(Account account)
        {
            try
            {
                _dataAccess.AddData(account);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Delete(int customerId)
        {
            try
            {
                _dataAccess.DeleteData(customerId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string Deposit(Account account , string inputAmount)
        {
            string message = "";
            if (decimal.TryParse(inputAmount, out decimal amount))
            {
                if (amount > 0)
                {
                    account.Balance += amount;
                    message = $"-Deposit successful. New Balance: {account.Balance} USD";
                }
                else
                {
                    message = "-Invalid amount. Please enter a positive value.";
                }
            }
            else
            {
                message = "-Invalid input. Please enter a valid amount.";
            }
            return message;
        }

        public Account Get(string mail, string password, int id)
        {
            return _dataAccess.GetData("", 0, id);
        }

        public Account GetWIban(string iban)
        {
            return _dataAccess.GetWIban(iban);
        }

        public string Transfer(Account account, string iban, string inputAmount)
        {
            try
            {
                string message = "";
                if (decimal.TryParse(inputAmount, out decimal amount))
                {
                    if (amount > 0 && amount <= account.Balance)
                    {
                        Account account1 = account;
                        account1 = GetWIban(iban);
                        account1.Balance += amount;
                        account.Balance -= amount;
                        Update(account1);
                        message = $"-Transfer to {iban} successful. New Balance: {account.Balance} USD";
                    }
                    else
                    {
                        message = "-Insufficient balance";
                    }
                }
                else
                {
                    message = "-Invalid input. Please enter a valid amount.";
                }
                return message;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Update(Account account)
        {
            try
            {
                _dataAccess.UpdateData(account);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string Withdraw(Account account ,string amountInput)
        {
            string message = "";
            if (decimal.TryParse(amountInput, out decimal amount))
            {
                if (amount > 0 && amount <= account.Balance)
                {
                    account.Balance -= amount;
                    message = $"-Withdrawal successful. New Balance: {account.Balance} USD";
                }
                else
                {
                    message = "-Insufficient balance or invalid amount.";
                }
            }
            else
            {
                message = "-Invalid input. Please enter a valid amount.";
            }
            return message;
        }
    }
}
