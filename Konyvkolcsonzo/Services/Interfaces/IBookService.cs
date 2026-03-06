using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Models;

namespace Konyvkolcsonzo.Services.Interfaces
{
    public interface IBookService
    {
        Task<Book> CreateBookAsync(CreateBookDto dto);
        Task<Book?> BorrowBookAsync(int bookId, int userId);
        Task<List<BorrowedBookDto>> GetBorrowedBooksAsync();
    }
}