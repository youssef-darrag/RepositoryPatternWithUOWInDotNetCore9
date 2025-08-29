using System.ComponentModel.DataAnnotations;

namespace RepositoryPatternWithUnitOfWork.Core.Models
{
    public class Author
    {
        public int Id { get; set; }

        [MaxLength(150)]
        public string Name { get; set; } = default!;
    }
}
