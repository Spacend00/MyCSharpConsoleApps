using LibraryManangment.Business;
using LibraryManangment.Data;
using LibraryManangment.DataAccess;
using System;
using System.Collections.Generic;

namespace LibraryManangment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            MainLoop();
        }

        private static void MainLoop()
        {
            BookService bookService = new BookService(new BookDal());
            Menu();
            bool isRunning = true;
            while (isRunning) 
            {
                Console.Write("Choose an Action: ");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) { continue; }
                switch (input)
                {
                    case "1":
                        Console.Write("Name: ");
                        string inputN = Console.ReadLine();
                        List<Book> bookFind = bookService.FindBook(inputN);
                        if(bookFind != null)
                        {
                            Console.WriteLine("\n");
                            foreach (Book book in bookFind)
                            {
                                Console.WriteLine($"Name: {book.Name} | Id: {book.Id} | Author: {book.Author} | Status: {book.Status}");
                                Console.WriteLine(new string('-', 65));
                            }
                            Console.WriteLine($"Books named '{inputN}' have been listed!");
                        }
                        else
                        {
                            Console.WriteLine($"There is no book called '{inputN}'");
                        }
                        break;
                    case "2":
                        if(bookService.List() != null)
                        {
                            Console.WriteLine("\n");
                            foreach (Book book in bookService.List())
                            {
                                Console.WriteLine($"Name: {book.Name} | Id: {book.Id} | Author: {book.Author} | Status: {book.Status}");
                                Console.WriteLine(new string('-', 65));
                            }
                            Console.WriteLine("The books in the library are listed!");
                        }
                        else
                        {
                            Console.WriteLine("There are no books in the library!");
                        }
                        
                        break;
                    case "3":
                        Console.Write("Id: ");
                        string inputI = Console.ReadLine();
                        string message1 = (bookService.Change(inputI, "Not Available") == true) ? "Book Borrowed!" : "This book is not available!";
                        Console.WriteLine(message1);
                        break;
                    case "4":
                        Console.Write("Id: ");
                        string inputIi = Console.ReadLine();
                        string message2 = (bookService.Change(inputIi, "Available") == true) ? "Book Returned!" : "This book already exists!";
                        Console.WriteLine(message2);
                        break;
                    case "5":
                        Console.Write("Name: ");
                        string inputName = Console.ReadLine();
                        Console.Write("Id: ");
                        string inputId = Console.ReadLine();
                        Console.Write("Author: ");
                        string inputAuthor = Console.ReadLine();
                        Book inputBook = new Book{ Name = inputName, Id = inputId, Author = inputAuthor, Status = "Available"};
                        string message3 = (bookService.Add(inputBook)) ? "Book Added!" : "This ID is available, try another ID.";
                        Console.WriteLine(message3);
                        break;
                    case "6":
                        Console.Write("Id: ");
                        string bookId = Console.ReadLine();
                        string message4 = (bookService.Delete(bookId)) ? "Book Deleted!" : "There are no books in this ID";
                        Console.WriteLine(message4);
                        break;
                    case "7":
                        Console.WriteLine("Program is ending...");
                        isRunning = false;
                        break;
                    default:
                        Console.Clear();
                        Menu();
                        break;
                }


            }
        }

        private static void Menu()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("       Library Management System");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("1. Search for Books");
            Console.WriteLine("2. List Books");
            Console.WriteLine("3. Borrow a Book (Id)");
            Console.WriteLine("4. Return Book (Id)");
            Console.WriteLine("5. Add a Book");
            Console.WriteLine("6. Delete a Book (Id)");
            Console.WriteLine("7. Exit");
            Console.WriteLine(new string('=', 40));
        }
    }
}
