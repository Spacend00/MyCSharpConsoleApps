using LibraryManangment.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LibraryManangment.DataAccess
{
    internal class BookDal : IBookDal
    {
        public void AddBook(Book book)
        {
            List<Book> books = ListBooks();
            books.Add(book);
            UpdateBook("Books.json",books);
        }

        public void UpdateBook(string fileName, List<Book> books)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string updatedJson = JsonSerializer.Serialize(books, options);
            File.WriteAllText(FileLine(fileName), updatedJson);
        }

        public string FileLine(string fileName)
        {
            string fileLine = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i<3; i++)
            {
                fileLine = Directory.GetParent(fileLine).FullName;
            }
            fileLine = Path.Combine(fileLine, "Data");
            fileLine = Path.Combine(fileLine, fileName);
            return fileLine;
        }

        public List<Book> GetBook(string name)
        {
            string jsonString = File.ReadAllText(FileLine("Books.json"));
            var books = new List<Book>();
            for (int i = 0; i < ListBooks().ToArray().Length; i++)
            {
                if (ListBooks()[i].Name == name)
                {
                    books.Add(ListBooks()[i]);
                }
            }
            return books;
        }

        public List<Book> ListBooks()
        {
            string jsonString = File.ReadAllText(FileLine("Books.json"));
            List<Book> books = JsonSerializer.Deserialize<List<Book>>(jsonString);
            return books;
        }

        public void DeleteBook(string id)
        {
            
            List<Book> books = ListBooks();
            for (int i = 0; i < books.Count; i++) 
            {
                if (books[i].Id == id)
                {
                    books.Remove(books[i]);
                    UpdateBook("Books.json", books);
                }
            }
            
        }

        public bool ChangeStatus(string id, string status)
        {

            List<Book> books = ListBooks();
            Book updatedBook = books.FirstOrDefault(b => b.Id == id);
            if(updatedBook != null)
            {
                updatedBook.Status = status;
                UpdateBook("Books.json", books);
                return true;
            }
            else { return false; }
            
        }
    }
}
