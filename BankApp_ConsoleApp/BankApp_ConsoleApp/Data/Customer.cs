using BankApp_ConsoleApp.Interfaces.DataInterfaces;

namespace BankApp_ConsoleApp.Data
{
    internal class Customer : IData
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerMail { get; set; }
        public string CustomerPassword { get; set; }
    }
}
