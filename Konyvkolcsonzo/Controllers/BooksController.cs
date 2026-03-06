using Konyvkolcsonzo.DTOs;
using Konyvkolcsonzo.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Konyvkolcsonzo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateBook(CreateBookDto dto)
        {
            var book = await _bookService.CreateBookAsync(dto);
            return Ok(book);
        }

        [HttpPut("{id}/borrow")]
        public async Task<ActionResult> BorrowBook(int id, BorrowBookDto dto)
        {
            var book = await _bookService.BorrowBookAsync(id, dto.UserId);
            if (book == null)
            {
                return NotFound("Book or user not found.");
            }

            return Ok(book);
        }

        [HttpGet("borrowed")]
        public async Task<ActionResult<List<BorrowedBookDto>>> GetBorrowedBooks()
        {
            var result = await _bookService.GetBorrowedBooksAsync();
            return Ok(result);
        }
    }
}
