using LibrarayWindowsForm.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarayWindowsForm.Interface
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book> GetByIdAsync(int id);
        Task InsertAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
    }
}

