using BooksIoWf2026.Data;
using BooksIoWf2026.Entities;
using BooksIoWf2026.Service.Common;
using BooksIoWf2026.Service.DTOs.Author;
using BooksIoWf2026.Service.DTOs.Book;
using BooksIoWf2026.Service.Interfaces;
using BooksIoWf2026.Service.Mappers;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BooksIoWf2026.Service.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IValidator<Author> _validator;
        private readonly IUnitOfWork _uow;
        public AuthorService(
            IValidator<Author> validator,
            IUnitOfWork unitOfWork)
        {
            _validator = validator;
            _uow = unitOfWork;
        }

        public Result Add(AuthorCreateDto authorDto)
        {
            var author = AuthorMapper.toEntity(authorDto);

            var result = _validator.Validate(author);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }
            if (_uow.Authors.ExistSameName(author.FirstName, author.LastName))
            {
                return Result.Failure("Author already exist!!!");

            }
            try
            {
                _uow.Authors.Add(author);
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
            var author = _uow.Authors.GetById(id);
            if (author == null)
            {
                return Result.Failure("Author Not Found");
            }
            if (_uow.Authors.HasBooks(id))
            {
                return Result.Failure("Author with asociated books");
            }
            try
            {
                _uow.Authors.Delete(id);
                _uow.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }
        }

        public Result<List<AuthorListDto>> GetAll()
        {
            var authors = _uow.Authors.GetAll()
                .Select(a => AuthorMapper
                .ToAuthorListDto(a))
                .ToList();
            return Result<List<AuthorListDto>>.Success(authors);
        }

        public Result<AuthorDetailsDto> GetById(int id)
        {
            var author = _uow.Authors.GetById(id);
            if (author == null) return Result<AuthorDetailsDto>.Failure("Author not Found");
            var authorDto = AuthorMapper.toAuthorDetailsDto(author);
            return Result<AuthorDetailsDto>.Success(authorDto);
        }

        public Result<AuthorDetailsDto> GetDetails(int id)
        {
            var result = _uow.Authors
                .Query()
                .AsNoTracking()
                .Where(a => a.AuthorId == id)
                .Select(a => new AuthorDetailsDto
                {
                    AuthorId = a.AuthorId,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Books = a.Books == null ? new List<BookListDto>() : a.Books
                        .Select(b => new BookListDto
                        {
                            BookId = b.BookId,
                            Title = b.Title
                        })
                        .ToList()
                })
                .FirstOrDefault();

            if (result is null)
                return Result<AuthorDetailsDto>.Failure("Author not found.");

            return Result<AuthorDetailsDto>.Success(result);
        }
        public Result<AuthorUpdateDto> GetForUpdate(int id)
        {
            var author = _uow.Authors.GetById(id);
            if (author == null) return Result<AuthorUpdateDto>.Failure("Author not found");
            var authorDto = AuthorMapper.ToAuthorUpdateDto(author);
            return Result<AuthorUpdateDto>.Success(authorDto);
        }

        public Result Update(AuthorUpdateDto authorDto)
        {
            var authorToValidate = AuthorMapper.toEntity(authorDto);
            var result = _validator.Validate(authorToValidate);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            Author? author = _uow.Authors.GetById(authorDto.AuthorId);
            if (author == null)
            {
                return Result.Failure("Author Not Found");

            }

            author.FirstName = authorDto.FirstName;
            author.LastName = authorDto.LastName;

            if (_uow.Authors.ExistSameName(author.FirstName, author.LastName, author.AuthorId))
            {
                return Result.Failure("Author already exist!!!");

            }
            try
            {
                //OJO VER OTRA COSA JODER!!!
                //_repository.Update(author);
                _uow.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }

        }

        Result<AuthorListDto> IAuthorService.GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}

