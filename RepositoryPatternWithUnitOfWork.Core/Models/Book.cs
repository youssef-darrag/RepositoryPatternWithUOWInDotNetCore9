using System.ComponentModel.DataAnnotations;

namespace RepositoryPatternWithUnitOfWork.Core.Models
{
    public class Book
    {
        public int Id { get; set; }

        [MaxLength(250)]
        public string Title { get; set; } = default!;

        public int AuthorId { get; set; }

        public Author? Author { get; set; }
    }
}
