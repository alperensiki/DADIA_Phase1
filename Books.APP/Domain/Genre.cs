using CORE.APP.Domain;
using System.ComponentModel.DataAnnotations;

namespace Books.APP.Domain
{
    public class Genre : Entity
    {
        [Required, StringLength(100)]
        public string Name { get; set; }

        // Navigation
        public List<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}