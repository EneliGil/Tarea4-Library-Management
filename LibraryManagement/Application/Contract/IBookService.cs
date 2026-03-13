using LibraryManagement.Models.Dtos;

namespace LibraryManagement.Application.Contract;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAll();

    Task<BookDto?> GetById(int id);

    Task<BookDto> Create(BookCreateDto dto);

    Task Update(int id, BookUpdateDto dto);

    Task Delete(int id);
}