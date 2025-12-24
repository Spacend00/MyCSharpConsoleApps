using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.DataInterfaces;
using System;
using System.Data.SqlClient;

namespace BankApp_ConsoleApp.Interfaces.DataAccessInterfaces
{
    internal interface IDataAccess<T> where T : IData
    {
        T GetData(string mail, int password, int customerId);
        T GetMail(string mail);
        void AddData(T data);
        void DeleteData(int id);
        void UpdateData(T data);
        void Connection(Action<SqlConnection> action);
        T GetWIban(string iban);
    }
}
