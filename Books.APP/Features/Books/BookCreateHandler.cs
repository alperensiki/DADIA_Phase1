using Books.APP.Domain;
using CORE.APP.Models;
using CORE.APP.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Features.Books
{
    public class BookCreateRequest : Request, IRequest<CommandResponse>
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

    public class BookCreateHandler : Service<Book>, IRequestHandler<BookCreateRequest, CommandResponse>
    {
        public BookCreateHandler(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Book> DbSet()
        {
            return base.DbSet().Include(b => b.Author);
        }

        public async Task<CommandResponse> Handle(BookCreateRequest request, CancellationToken cancellationToken)
        {
            if (await DbSet().AnyAsync(b => b.Name == request.Name.Trim(), cancellationToken))
                return Error("Book with that name already exists!");

            var entity = new Book
            {
                Name = request.Name.Trim(),
                AuthorId = request.AuthorId,
                Price = request.Price,
                PublishDate = request.PublishDate,
                IsTopSeller = request.IsTopSeller,
                NumberOfPages = request.NumberOfPages,
                BookGenres = request.GenreIds.Select(gId => new BookGenre { GenreId = gId }).ToList()
            };

            await CreateAsync(entity, cancellationToken);
            return Success("Book created successfully.", entity.Id);
        }
    }
}