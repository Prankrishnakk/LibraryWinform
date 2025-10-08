using LibrarayWindowsForm.Interface;
using LibrarayWindowsForm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarayWindowsForm.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public Task<List<Book>> GetAllBooksAsync() => _repo.GetAllAsync();
        public Task<Book> GetBookByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task AddBookAsync(Book book) => _repo.InsertAsync(book);
        public Task UpdateBookAsync(Book book) => _repo.UpdateAsync(book);
        public Task DeleteBookAsync(int id) => _repo.DeleteAsync(id);
    }
}
