using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.BusinesInterfaces;
using BankApp_ConsoleApp.Interfaces.DataAccessInterfaces;
using System;

namespace BankApp_ConsoleApp.Busines
{
    internal class CreditService : IService<Credit>
    {
        IDataAccess<Credit> _dataAccess;    
        public CreditService(IDataAccess<Credit> dataAccess) 
        {
            _dataAccess = dataAccess;
        }
        public bool Add(Credit data)
        {
            bool isAdded = false;
            try
            {
                _dataAccess.AddData(data);
                isAdded = true;
            }
            catch(Exception)
            {
                throw;
            }
            return isAdded;
        }

        public void Delete(int customerId)
        {
            _dataAccess.DeleteData(customerId);
        }

        public string Deposit(Credit data, string inputAmount)
        {
            throw new NotImplementedException();
        }

        public Credit Get(string mail, string password, int id)
        {
            return _dataAccess.GetData("", 0, id);
        }

        public string Transfer(Credit data, string iban, string inputAmount)
        {
            throw new NotImplementedException();
        }

        public void Update(Credit data)
        {
            _dataAccess.UpdateData(data);
        }

        public string Withdraw(Credit data, string inputAmount)
        {
            throw new NotImplementedException();
        }
    }
}
