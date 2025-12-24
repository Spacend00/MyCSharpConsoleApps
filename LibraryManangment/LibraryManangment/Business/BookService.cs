using LibraryManangment.Data;
using LibraryManangment.DataAccess;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManangment.Business
{
    internal class BookService : IBookService
    {
        private IBookDal _bookDal;
        public BookService(IBookDal bookDal)
        {
            _bookDal = bookDal;
        }

        public List<Book> List()
        {
            return _bookDal.ListBooks();
        }

        public List<Book> FindBook(string name)
        {
            return _bookDal.GetBook(name);
        }
        public bool Add(Book book)
        {
            Book getBook = _bookDal.ListBooks().FirstOrDefault(b => b.Id == book.Id);
            bool notAvaible = (getBook == null)? true : false;
            if (notAvaible == true) 
            {
                _bookDal.AddBook(book);
            }
            return notAvaible;
            
        }

        public bool Delete(string id)
        {
            _bookDal.DeleteBook(id);
            Book getBook = _bookDal.ListBooks().FirstOrDefault(b => b.Id == id);
            bool isDeleted = (getBook == null)? true : false;
            return isDeleted;
        }
        public bool Change(string id, string status)
        {
            Book getBook = _bookDal.ListBooks().FirstOrDefault(b => b.Id == id);
            bool isChange = (getBook != null && getBook.Status != status) ? _bookDal.ChangeStatus(id, status) : false;
            return isChange;
        } 
    }
}
