using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.Interfaces.DataInterfaces;

namespace BankApp_ConsoleApp.Interfaces.BusinesInterfaces
{
    internal interface IService<T> where T : IData
    {
        T Get(string mail, string password, int id);
        bool Add(T data);
        void Delete(int customerId);
        void Update(T data);
        string Withdraw(T data , string inputAmount);
        string Deposit(T data, string inputAmount);
        string Transfer(T data, string iban, string inputAmount);

    }
}
