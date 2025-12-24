using BankApp_ConsoleApp.BankAppUI;
using BankApp_ConsoleApp.Busines;
using BankApp_ConsoleApp.Data;
using BankApp_ConsoleApp.DataAccessLayer;
using System;

namespace BankApp_ConsoleApp
{
    internal class Program
    {
        static Customer _customer = new Customer();
        static void Main(string[] args)
        {
            MenuLoop();
            
        }

        private static void MenuLoop()
        {
            ShowMenu();
            while (true)
            {
                Console.Write("Select an option: ");
                string input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        CaseOne();
                        break;
                    case "2":
                        CaseTwo();
                        break;
                    case "3":
                        Console.WriteLine("-Exiting the application.");
                        return;
                    default:
                        ShowMenu();
                        Console.WriteLine("-Invalid option. Please try again.");
                        break;
                }
            }

        }

        private static void CaseOne()
        {
            Console.Clear();
            Console.WriteLine("======= Login =======");
            Console.Write("Mail: ");
            string mail = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            try 
            { 
                CustomerService customerService = new CustomerService(new CustomerDal());
                if (customerService.Get(mail, password, 0) != null)
                {
                    _customer = customerService.Get(mail, password, 0);
                    if (_customer.CustomerMail != null)
                    {
                        Console.Clear();
                        Console.WriteLine("Login successful.");
                        LoginUI loginUI = new LoginUI();
                        loginUI._loginCustomer = _customer;
                        loginUI.GetAccount();
                        loginUI.LoginnedLoop();
                    }
                    else
                    {
                        ShowMenu();
                        Console.WriteLine("-Invalid mail or password. Please try again.");
                    }
                }
                else
                {
                    Console.WriteLine("-User not found.");
                }

                
            }
            catch (Exception ex)
            {
                ShowMenu();
                Console.WriteLine($"-Error during login: {ex.Message}");
            }
        }

        private static void CaseTwo()
        {
            Console.Clear();
            Console.WriteLine("-Password must be numeric and greater by than 6 character");
            Console.WriteLine("======= Register =======");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Surname: ");
            string surbame = Console.ReadLine();
            Console.Write("Mail: ");
            string mail = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            if(int.TryParse(password, out int value))
            {
                if(value.ToString().Length >= 6)
                {
                    try
                    {
                        Customer customer = new Customer
                        {
                            CustomerName = name,
                            CustomerSurname = surbame,
                            CustomerMail = mail,
                            CustomerPassword = password
                        };
                        CustomerService customerService = new CustomerService(new CustomerDal());
                        if (customerService.Add(customer) != true)
                        {
                            ShowMenu();
                            Console.WriteLine("-Registration successful.");
                        }
                        else
                        {
                            ShowMenu();
                            Console.WriteLine("-Mail already in use. Please try again.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"-Error during registration: {ex.Message}");
                    }
                }
                else
                {
                    ShowMenu();
                    Console.WriteLine("-Password must be greater than 6. Please try again.");
                }
            }
            else
            {
                ShowMenu();
                Console.WriteLine("-Password must be numeric. Please try again.");                    
            }
                
        }

        private static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("======= Bank App ========");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");
            Console.WriteLine(new string('=', 15));
        }
    }
}
