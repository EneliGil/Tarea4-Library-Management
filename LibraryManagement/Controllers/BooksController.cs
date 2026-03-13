using LibraryManagement.Application.Contract;
using LibraryManagement.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAll()
        {
            var books = await _service.GetAll();
            return Ok(books);
        }


        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var book = await _service.GetById(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult> Create(BookCreateDto dto)
        {
            var createdBook = await _service.Create(dto);

            return Ok(createdBook);
        }

        // PUT: api/books/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, BookUpdateDto dto)
        {
            await _service.Update(id, dto);

            return Ok();
        }


        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.Delete(id);

            return Ok();
        }
    }
}
