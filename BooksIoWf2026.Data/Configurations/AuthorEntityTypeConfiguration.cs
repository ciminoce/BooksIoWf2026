using BooksIoWf2026.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BooksIo2026.Data.Configurations
{
    public class AuthorEntityTypeConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.HasIndex(a => new { a.FirstName, a.LastName }, "IX_Authors_FirstName_LastName")
                .IsUnique();
            builder.Property(a => a.FirstName).IsRequired()
                .HasMaxLength(50);
            builder.Property(a => a.LastName).IsRequired()
                .HasMaxLength(50);
            builder.Property(a => a.RowVersion)
                .IsRowVersion(); // Configura la propiedad RowVersion para control de concurrencia

        }
    }
}
