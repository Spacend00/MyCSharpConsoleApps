using LibraryManangment.Data;
using System.Collections.Generic;

namespace LibraryManangment.DataAccess
{
    internal interface IBookDal
    {
        string FileLine(string fileName);
        List<Book> ListBooks();
        void UpdateBook(string fileName, List<Book> books);
        List<Book> GetBook(string name);
        void AddBook(Book book);
        void DeleteBook(string name);
        bool ChangeStatus(string id, string status);

    }
}
