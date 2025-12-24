using LibraryManangment.Data;
using System.Collections.Generic;

namespace LibraryManangment.Business
{
    internal interface IBookService
    {
        List<Book> List();
        List<Book> FindBook(string name);
        bool Add(Book book);
        bool Delete(string id);
        bool Change(string id, string status);
    }
}
