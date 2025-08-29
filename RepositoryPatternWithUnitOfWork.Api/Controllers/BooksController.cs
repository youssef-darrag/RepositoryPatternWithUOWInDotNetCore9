using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUnitOfWork.Core;
using RepositoryPatternWithUnitOfWork.Core.Consts;
using RepositoryPatternWithUnitOfWork.Core.Models;

namespace RepositoryPatternWithUnitOfWork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BooksController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var book = _unitOfWork.Books.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("GetByIdAsync/{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_unitOfWork.Books.GetAll());
        }

        [HttpGet("GetByName/{name}")]
        public IActionResult GetByName(string name)
        {
            var book = _unitOfWork.Books.Find(b => b.Title == name, new[] { "Author" });
            if (book == null)
            {
                return NotFound();
            }

            return Ok(book);
        }

        [HttpGet("GetAllWithAuthors/{name}")]
        public IActionResult GetAllWithAuthors(string name)
        {
            var books = _unitOfWork.Books.FindAll(b => b.Title.Contains(name), new[] { "Author" });

            return Ok(books);
        }

        [HttpGet("GetOrdered/{name}")]
        public IActionResult GetOrdered(string name)
        {
            var books = _unitOfWork.Books.FindAll(b => b.Title.Contains(name), null, null, b => b.Id, OrderBy.Descending);

            return Ok(books);
        }

        [HttpPost("AddOne")]
        public IActionResult AddOne([FromBody] Book book)
        {
            var addedBook = _unitOfWork.Books.Add(book);
            _unitOfWork.Complete();

            return Ok(addedBook);
        }
    }
}
