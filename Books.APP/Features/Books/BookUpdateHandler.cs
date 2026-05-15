using Books.APP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Features.Books
{
    public class BookUpdateRequest : Request, IRequest<CommandResponse>
    {
        [Required, StringLength(175)]
        public string Name { get; set; }
        [Required]
        public int AuthorId { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public DateTime PublishDate { get; set; }
        [Required]
        public bool IsTopSeller { get; set; }
        public short? NumberOfPages { get; set; }
        public List<int> GenreIds { get; set; } = new List<int>();
    }

    public class BookUpdateHandler : Service<Book>, IRequestHandler<BookUpdateRequest, CommandResponse>
    {
        public BookUpdateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> DbSet()
        {
            return base.DbSet().Include(b => b.BookGenres);
        }

        public async Task<CommandResponse> Handle(BookUpdateRequest request, CancellationToken cancellationToken)
        {
            if (await DbSet().AnyAsync(b => b.Name == request.Name.Trim() && b.Id != request.Id, cancellationToken))
                return Error("Book with that name already exists!");

            var entity = await DbSet().SingleOrDefaultAsync(b => b.Id == request.Id, cancellationToken);
            if (entity is null)
                return Error("Book not found!");

            entity.Name = request.Name.Trim();
            entity.AuthorId = request.AuthorId;
            entity.Price = request.Price;
            entity.PublishDate = request.PublishDate;
            entity.IsTopSeller = request.IsTopSeller;
            entity.NumberOfPages = request.NumberOfPages;

            Delete(entity.BookGenres);
            entity.BookGenres = request.GenreIds.Select(gId => new BookGenre { GenreId = gId }).ToList();

            await UpdateAsync(entity, cancellationToken);
            return Success("Book updated successfully.", entity.Id);
        }
    }
}