using BankApp_ConsoleApp.Interfaces.DataInterfaces;

namespace BankApp_ConsoleApp.Data
{
    internal class Account : IData
    {
        public int AccountId { get; set; }
        public int CustomerId { get; set; }
        public string IBAN { get; set; }
        public decimal Balance { get; set; }
    }
}
