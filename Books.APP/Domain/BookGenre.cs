using CORE.APP.Domain;

namespace Books.APP.Domain
{
    public class BookGenre : Entity
    {
        public int BookId { get; set; }
        public int GenreId { get; set; }

        // Navigation
        public Book Book { get; set; }
        public Genre Genre { get; set; }
    }
}