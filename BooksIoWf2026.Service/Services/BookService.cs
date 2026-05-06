using BooksIoWf2026.Data;
using BooksIoWf2026.Entities;
using BooksIoWf2026.Service.Common;
using BooksIoWf2026.Service.DTOs.Book;
using BooksIoWf2026.Service.Interfaces;
using BooksIoWf2026.Service.Mappers;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BooksIo2026.Service.Services
{
    public class BookService : IBookService
    {
        private readonly IValidator<Book> _validator;
        private readonly IUnitOfWork _uow;
        public BookService(
            IValidator<Book> validator,
            IUnitOfWork unitOfWork)
        {
            _validator = validator;
            _uow = unitOfWork;
        }

        public Result Add(BookCreateDto bookDto)
        {
            var book = BookMapper.toEntity(bookDto);

            var result = _validator.Validate(book);
            if (!result.IsValid)
            {

                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }
            if (_uow.Books.ExistSameName(book.Title, book.BookId))
            {
                return Result.Failure("Book already exist!!!");

            }
            try
            {
                _uow.Books.Add(book);
                _uow.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }

        }

        public Result Delete(int id)
        {

            try
            {
                _uow.Books.Delete(id);
                _uow.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }
        }

        public List<BookListDto> GetAll()
        {
            return _uow.Books.GetAll()
                .Select(b => BookMapper.ToBookListDto(b))
                .ToList();
        }

        public Result<List<BookListDto>> GetBooksByPublisher(int publisherId)
        {
            var publisherExists = _uow.Publishers.GetById(publisherId);

            if (publisherExists == null)
                return Result<List<BookListDto>>.Failure("Publisher not found.");
            //OJO no mapear en la proyección
            var books = _uow.Books.Query()
                .AsNoTracking()
                .Where(b => b.PublisherId == publisherId)
                .Select(b => new BookListDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Price = b.Price,
                    Stock = b.Stock,
                    AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                    PublisherName = b.Publisher.Name
                })
                .OrderBy(b => b.Title)
                .ToList();
            return Result<List<BookListDto>>.Success(books);
        }

        public Result<List<BooksGroupByPublisherDto>> GetBooksGroupByPublisher()
        {
            var qeury = _uow.Books.Query().AsNoTracking()
                .GroupBy(b => new { b.PublisherId, b.Publisher.Name })
                .Select(g => new BooksGroupByPublisherDto
                {
                    PublisherId = g.Key.PublisherId,
                    PublisherName = g.Key.Name,
                    TotalBooks = g.Count(),
                    TotalStock = g.Sum(b => b.Stock)
                }).ToList();
            return Result<List<BooksGroupByPublisherDto>>.Success(qeury);
        }

        public BookDetailDto? GetById(int id)
        {
            var book = _uow.Books.GetById(id);
            if (book == null) return null;
            return BookMapper.ToBookDetailDto(book);
        }

        public BookUpdateDto? GetForUpdate(int id)
        {
            var book = _uow.Books.GetById(id);
            if (book == null) return null;
            return BookMapper.ToBookUpdateDto(book);
        }

        public Result Update(BookUpdateDto bookDto)
        {
            var bookToValidate = BookMapper.toEntity(bookDto);
            var result = _validator.Validate(bookToValidate);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            Book? book = _uow.Books.GetById(bookDto.BookId);
            if (book == null)
            {
                return Result.Failure("Book Not Found");

            }

            book.Title = bookDto.Title;
            book.AuthorId = bookDto.AuthorId;
            book.PublisherId = bookDto.PublisherId;
            book.PublishedDate = bookDto.PublishedDate;
            book.Price = bookDto.Price;
            book.Stock = bookDto.Stock;
            book.IsActive = bookDto.IsActive;

            if (_uow.Books.ExistSameName(book.Title, book.BookId))
            {
                return Result.Failure("Book already exist!!!");

            }
            try
            {
                //OJO VER OTRA COSA JODER!!!
                //_repository.Update(book);
                _uow.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }

        }
    }

}
