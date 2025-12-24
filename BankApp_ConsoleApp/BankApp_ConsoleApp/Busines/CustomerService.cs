using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.DataAccessLayer;
using BankApp_ConsoleApp.Interfaces.BusinesInterfaces;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;

namespace BankApp_ConsoleApp.Busines
{
    internal class CustomerService : IService<Customer>
    {
        IDataAccess<Customer> _dataAccess;
        public CustomerService(CustomerDal customerDal) 
        {
            _dataAccess = customerDal;
        }
        public bool Add(Customer customer)
        {        
            bool isAvaible = false;
            Customer getCustomer = GetMail(customer.CustomerMail);
            if (getCustomer.CustomerMail != customer.CustomerMail) 
            {
                _dataAccess.AddData(customer);
                getCustomer = Get(customer.CustomerMail, customer.CustomerPassword, 0);
                if(getCustomer.CustomerMail != customer.CustomerMail)
                {
                    AccountDal accountDal = new AccountDal();
                    Account account = new Account()
                    {
                        CustomerId = getCustomer.CustomerId,
                        IBAN = "TR" + new Random().Next(100000000, 999999999).ToString(),
                        Balance = 0.0m
                    };
                    accountDal.AddData(account);
                }
            }
            else
            {
                isAvaible = true;
            }
            return isAvaible;
        }

        public void Delete(int customerId)
        {
            _dataAccess.DeleteData(customerId);
        }

        public Customer Get(string mail, string password, int id)
        {
            int password1 = int.Parse(password);
            return _dataAccess.GetData(mail, password1, id);
        }
        private Customer GetMail(string mail)
        {
            return _dataAccess.GetMail(mail);
        }

        public void Update(Customer customer)
        {
            _dataAccess.UpdateData(customer);
        }

        public string Withdraw(Customer data, string inputAmount)
        {
            return null;
        }

        public string Deposit(Customer data, string inputAmount)
        {
            return null;
        }

        public string Transfer(Customer data, string iban, string inputAmount)
        {
            return null;
        }
    }
}
