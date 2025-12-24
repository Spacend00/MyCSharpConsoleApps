using BankApp_ConsoleApp.Busines;
using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.DataAccessLayer;
using System;

namespace BankApp_ConsoleApp.BankAppUI
{
    internal class LoginUI
    {
        private AccountService _accountService;
        private Account _account = new Account();
        internal Customer _loginCustomer = new Customer();
        public LoginUI() 
        {
            AccountService accountService = new AccountService(new AccountDal());
            _accountService = accountService;
        }

        internal void GetAccount()
        {
            _account = _accountService.Get("", "", _loginCustomer.CustomerId);
        }
        
        internal void LoginnedMenu()
        {
            Console.WriteLine($"--- Welcome {_loginCustomer.CustomerName} ---");            
            Console.WriteLine($"IBAN: {_account.IBAN.Trim()} | Balance: {_account.Balance} USD");
            Console.WriteLine("======== Main Menu ========");
            Console.WriteLine("1. Withraw Money");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Money Transfer");
            Console.WriteLine("4. Payments");
            Console.WriteLine("5. Credits");
            Console.WriteLine("6. Settings");
            Console.WriteLine("7. Logout");
            Console.WriteLine(new string('=', 15));
        }

        internal void LoginnedLoop() 
        {
            LoginnedMenu();
            bool isRunning = true;
            while (isRunning)
            {
                Console.Write("Select an option (Menu): ");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        LoginnedChaseOne();
                        break;
                    case "2":
                        LoginnedChaseTwo();
                        break;
                    case "3":
                        LoginnedChaseThree();
                        break;
                    case "4":
                        LoginnedChaseFour();
                        break;
                    case "5":
                        LoginnedChaseFive();
                        break;
                    case "6":         
                        LoginnedChaseSix();
                        break;
                    case "7":
                        Console.WriteLine("-Logging out.");
                        isRunning = false;
                        _accountService.Update(_account);
                        CustomerService customerService = new CustomerService(new CustomerDal());
                        customerService.Update(_loginCustomer);
                        break;
                    default:
                        Console.Clear();
                        LoginnedMenu();
                        Console.WriteLine("-Invalid option. Please try again.");
                        break;
                }
            }
        }
        private void LoginnedChaseOne()
        {
            Console.Write("Enter Amount: ");
            string amountInput = Console.ReadLine();
            Console.WriteLine(_accountService.Withdraw(_account, amountInput));
        }

        private void LoginnedChaseTwo()
        {
            Console.Write("Enter Amount: ");
            string amountInput = Console.ReadLine();
            Console.WriteLine(_accountService.Deposit(_account, amountInput));
        }

        private void LoginnedChaseThree()
        {
            Console.Write("Enter IBAN: ");
            string iban = Console.ReadLine();
            Console.Write("Enter Amount: ");
            string amountInput = Console.ReadLine();
            Console.WriteLine(_accountService.Transfer(_account, iban, amountInput));
        }

        private void LoginnedChaseFour()
        {
            Credit credit = new Credit();
            CreditService creditService = new CreditService(new CreditDal());            
            Console.Clear();
            Console.WriteLine("======= Payments =======");
            Console.WriteLine("1. Credit Payment");
            Console.WriteLine("2. Back to Main Menu");
            Console.WriteLine(new string('=', 15));
            while (true)
            {
                credit = creditService.Get("", "", _loginCustomer.CustomerId);
                Console.Write("Select an option (Payments): ");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        if (credit != null && credit.CreditMonthPaid != credit.CreditMonthLimit)
                        {
                            int perMonthPaid = Convert.ToInt32(credit.CreditDebt) / (credit.CreditMonthLimit - credit.CreditMonthPaid);
                            Console.WriteLine($"-Your monthly payment amount is: {perMonthPaid} USD and last {credit.CreditMonthPaid}/{credit.CreditMonthLimit} month. TotalDebt: {credit.CreditDebt}");
                            Console.WriteLine("1. Pay");
                            Console.WriteLine("2. Pay Full (%12 discount)");
                            Console.WriteLine("3. Back to Payments Menu");
                            Console.Write("Select an option (Credit Payments): ");
                            string inputPay = Console.ReadLine();
                            switch (inputPay)
                            {
                                case "1":
                                    Console.Write("Are you pay (Y/N): ");
                                    string confirmPay = Console.ReadLine();
                                    if (confirmPay.ToLower() == "y")
                                    {
                                        if (_account.Balance >= perMonthPaid)
                                        {
                                            credit.CreditDebt -= perMonthPaid;
                                            credit.CreditMonthPaid += 1;
                                            _account.Balance -= perMonthPaid;
                                            if (credit.CreditMonthPaid == credit.CreditMonthLimit)
                                            {
                                                Console.WriteLine("-You have paid off your credit in full. Congratulations!");
                                                creditService.Delete(_loginCustomer.CustomerId);
                                            }
                                            else
                                            {
                                                creditService.Update(credit);
                                                _accountService.Update(_account);
                                                Console.WriteLine("-Payment successful.");
                                            }

                                        }
                                        else
                                        {
                                            Console.WriteLine("-Insufficient balance for payment.");
                                        }
                                    }
                                    else if (confirmPay.ToLower() == "n")
                                    {
                                        Console.WriteLine("-Payment cancelled.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("-Invalid input. Payment cancelled.");
                                    }
                                    return;
                                case "2":
                                    decimal debtAmount = credit.CreditDebt - ((credit.CreditDebt * 12) / 100);
                                    Console.WriteLine($"-Your total debt amount is: {debtAmount} USD");
                                    Console.Write("Are you pay (Y/N): ");
                                    string confirm = Console.ReadLine();
                                    if (confirm.ToLower() == "y")
                                    {
                                        if (_account.Balance >= credit.CreditDebt)
                                        {
                                            _account.Balance -= debtAmount;
                                            credit.CreditDebt = 0;
                                            credit.CreditMonthPaid = credit.CreditMonthLimit;
                                            creditService.Delete(credit.CustomerId);
                                            _accountService.Update(_account);
                                            Console.WriteLine("-Full payment successful.");
                                        }
                                        else
                                        {
                                            Console.WriteLine("-Insufficient balance for full payment.");
                                        }
                                    }
                                    else if (confirm.ToLower() == "n")
                                    {
                                        Console.WriteLine("-Full payment cancelled.");                                   
                                    }
                                    else
                                    {
                                        Console.WriteLine("-Invalid input. Full payment cancelled.");
                                    }
                                        return;
                                case "3":
                                    return;
                                default:
                                    Console.WriteLine("Select an action!");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("-You do not have any active credits.");
                        }
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("Select an option!");
                        break;
                }
            }
                
        }

        private void LoginnedChaseFive()
        {
            Credit credit = new Credit();
            CreditService creditService = new CreditService(new CreditDal());
            if (creditService.Get("", "", _loginCustomer.CustomerId).CustomerId != _loginCustomer.CustomerId)
            {
                credit.CustomerId = _loginCustomer.CustomerId;
                
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("======= Credits =======");
                    Console.WriteLine("1. Credit: 10000 | 3-Mon | %15");
                    Console.WriteLine("2. Credit: 10000 | 6-Mon | %20");
                    Console.WriteLine("3. Credit: 20000 | 3-Mon | %12");
                    Console.WriteLine("4. Credit: 20000 | 6-Mon | %16");
                    Console.WriteLine("5. Back to Main Menu");
                    Console.WriteLine(new string('=', 15));
                    Console.Write("Select Credit: ");
                    string input = Console.ReadLine();
                    switch (input)
                    {
                        case "1":
                            credit.CreditLimit = 10000;
                            credit.CreditDebt = 10000 + 1500;
                            credit.CreditMonthLimit = 3;
                            credit.CreditMonthPaid = 0;
                            if(creditService.Add(credit) == true)
                            {
                                _account.Balance += 10000;
                                _accountService.Update(_account);
                                Console.WriteLine("-Credit application successful.");
                                Console.WriteLine("-10,000 USD has been added to your account.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("-Credit application failed.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            return;
                        case "2":
                            credit.CreditLimit = 10000;
                            credit.CreditDebt = 10000 + 2000;
                            credit.CreditMonthLimit = 6;
                            credit.CreditMonthPaid = 0;
                            if (creditService.Add(credit) == true)
                            {
                                _account.Balance += 10000;
                                _accountService.Update(_account);
                                Console.WriteLine("-Credit application successful.");
                                Console.WriteLine("-10,000 USD has been added to your account.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("-Credit application failed.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            return;
                        case "3":
                            credit.CreditLimit = 20000;
                            credit.CreditDebt = 20000 + 3000;
                            credit.CreditMonthLimit = 3;
                            credit.CreditMonthPaid = 0;
                            if(creditService.Add(credit) == true)
                            {
                                _account.Balance += 20000;
                                _accountService.Update(_account);
                                Console.WriteLine("-Credit application successful.");
                                Console.WriteLine("-20,000 USD has been added to your account.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("-Credit application failed.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            return;
                        case "4":
                            credit.CreditLimit = 20000;
                            credit.CreditDebt = 20000 + 4000;
                            credit.CreditMonthLimit = 6;
                            credit.CreditMonthPaid = 0;
                            if(creditService.Add(credit) == true)
                            {
                                _account.Balance += 20000;
                                _accountService.Update(_account);
                                Console.WriteLine("-Credit application successful.");
                                Console.WriteLine("-20,000 USD has been added to your account.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("-Credit application failed.");
                                Console.WriteLine("Press any key return to menu");
                                Console.ReadKey();
                            }
                            return;
                        case "5":
                            return;
                        default:
                            Console.WriteLine("Select an credit!");
                            break;
                    }
                }
            }
            else 
            {
                Console.WriteLine("-You already have an active credit.");
                Console.WriteLine("-Press any button for return the menu.");
                Console.ReadKey();
            }           

        }

        private void LoginnedChaseSix()
        {
            Console.Clear();
            Console.WriteLine("======= Settings =======");
            Console.WriteLine("1. Change Name");
            Console.WriteLine("2. Change Surname");
            Console.WriteLine("3. Change Mail");
            Console.WriteLine("4. Change Password");
            Console.WriteLine("5. Back to Main Menu");
            Console.WriteLine(new string('=', 15));
            while (true)
            {
                Console.Write("Select an option: ");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        Console.Write("Enter new name: ");
                        string newName = Console.ReadLine();
                        _loginCustomer.CustomerName = newName;
                        Console.WriteLine("-Name updated successfully.");
                        break;
                    case "2":
                        Console.Write("Enter new surname: ");
                        string newSurname = Console.ReadLine();
                        _loginCustomer.CustomerSurname = newSurname;
                        Console.WriteLine("-Surname updated successfully.");
                        break;
                    case "3":
                        Console.Write("Enter new mail: ");
                        string newMail = Console.ReadLine();
                        _loginCustomer.CustomerMail = newMail;
                        Console.WriteLine("-Mail updated successfully.");
                        break;
                    case "4":
                        Console.Write("Enter new password: ");
                        string newPassword = Console.ReadLine();
                        _loginCustomer.CustomerPassword = newPassword;
                        Console.WriteLine("-Password updated successfully.");
                        break;
                    case "5":
                        Console.WriteLine("-Returning to Main Menu.");
                        return;
                    default:
                        Console.WriteLine("-Invalid option. Please try again.");
                        break;
                }
            
            }
        }

    }
}
