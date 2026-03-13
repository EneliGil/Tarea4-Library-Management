using LibraryManagement.Application.Contract;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Models.Dtos;

namespace LibraryManagement.Application.Service;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BookDto>> GetAll()
    {
        var books = await _repository.GetAll();

        return books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Author = b.Author,
            Year = b.Year
        });
    }

    public async Task<BookDto?> GetById(int id)
    {
        var book = await _repository.GetById(id);

        if (book == null) return null;

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Year = book.Year
        };
    }

    public async Task<BookDto> Create(BookCreateDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Year = dto.Year
        };

        var created = await _repository.Create(book);

        return new BookDto
        {
            Id = created.Id,
            Title = created.Title,
            Author = created.Author,
            Year = created.Year
        };
    }

    public async Task Update(int id, BookUpdateDto dto)
    {
        var book = await _repository.GetById(id);

        if (book == null) return;

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.Year = dto.Year;

        await _repository.Update(book);
    }

    public async Task Delete(int id)
    {
        await _repository.Delete(id);
    }
}