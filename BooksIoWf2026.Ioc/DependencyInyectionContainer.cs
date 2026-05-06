using BooksIo2026.Data.Repositories;
using BooksIo2026.Service.Services;
using BooksIoWf2026.Data;
using BooksIoWf2026.Data.Interfaces;
using BooksIoWf2026.Data.Repositories;
using BooksIoWf2026.Entities;
using BooksIoWf2026.Service.Interfaces;
using BooksIoWf2026.Service.Services;
using BooksIoWf2026.Service.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BooksIoWf2026.Ioc
{
    public static class DependencyInyectionContainer
    {
        public static IServiceProvider Configure()
        {
            var services = new ServiceCollection();

            services.AddDbContext<BooksDbContext>();

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IValidator<Author>, AuthorValidator>();

            services.AddScoped<IPublisherRepository, PublisherRepository>();
            services.AddScoped<IPublisherService, PublisherService>();
            services.AddScoped<IValidator<Publisher>, PublisherValidator>();

            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IValidator<Book>, BookValidator>();


            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services.BuildServiceProvider();
        }
    }
}
