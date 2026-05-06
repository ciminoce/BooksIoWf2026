using BooksIoWf2026.Service.Common;
using BooksIoWf2026.Service.DTOs.Book;

namespace BooksIoWf2026.Service.Interfaces
{
    public interface IBookService
    {
        List<BookListDto> GetAll();
        BookUpdateDto? GetForUpdate(int id);
        BookDetailDto? GetById(int id);
        Result Add(BookCreateDto bookDto);
        Result Update(BookUpdateDto bookDto);
        Result Delete(int id);
        Result<List<BooksGroupByPublisherDto>> GetBooksGroupByPublisher();
        Result<List<BookListDto>> GetBooksByPublisher(int publisherId);
    }
}
