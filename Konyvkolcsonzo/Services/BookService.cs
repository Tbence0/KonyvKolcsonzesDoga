using Konyvkolcsonzo.Data;
using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Models;
using Konyvkolcsonzo.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Konyvkolcsonzo.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Book> CreateBookAsync(CreateBookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> BorrowBookAsync(int bookId, int userId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return null;
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return null;
            }

            book.UserId = userId;
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<List<BorrowedBookDto>> GetBorrowedBooksAsync()
        {
            return await _context.Books
                .Where(b => b.UserId != null)
                .Include(b => b.User)
                .Select(b => new BorrowedBookDto
                {
                    Title = b.Title,
                    Author = b.Author,
                    BorrowerUsername = b.User!.Username
                })
                .ToListAsync();
        }
    }
}