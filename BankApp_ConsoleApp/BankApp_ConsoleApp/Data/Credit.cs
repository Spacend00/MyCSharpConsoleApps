using BankApp_ConsoleApp.Interfaces.DataInterfaces;

namespace BankApp_ConsoleApp.Data
{
    internal class Credit : IData
    {
        public int CreditId { get; set; }
        public int CustomerId { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal CreditDebt { get; set; }
        public int CreditMonthPaid { get; set; }
        public int CreditMonthLimit { get; set; }
    }
}
