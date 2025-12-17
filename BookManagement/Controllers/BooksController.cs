using BookManagement.Data;
using BookManagement.Models;
using BookManagement.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public BooksController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            var books = dbContext.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Select(b => new
                {
                    b.Id,
                    b.Bookd,
                    Author = b.Author.Name,
                    Genre = b.Genre.Name,
                    b.Prize
                })
                .ToList();

            return Ok(books);
        }

        
        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetBookById(Guid id)
        {
            var book1 = dbContext.Books.Include(b => b.Author).Include(b => b.Genre).Where(b => b.Id == id).Select(b => new
    {
        b.Id,
        b.Bookd,
        Author = b.Author.Name,
        Genre = b.Genre.Name,
        b.Prize
    }).FirstOrDefault();

         if (book1 == null)
            return NotFound();

         return Ok(book1);

        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateBook(Guid id, UpdateBookDta updateBookDta)
        {
            var book2 = dbContext.Books.Find(id);

            if (book2 == null)
                return NotFound();

            // AUTHOR CHECK
            var author2 = dbContext.Authors
                .FirstOrDefault(a => a.Name == updateBookDta.Author_Name);

            if (author2 == null)
            {
                author2 = new Author
                {
                    Name = updateBookDta.Author_Name
                };
                dbContext.Authors.Add(author2);
                dbContext.SaveChanges();
            }

            // GENRE CHECK
            var genre2 = dbContext.Genres
                .FirstOrDefault(g => g.Name == updateBookDta.Genre);

            if (genre2 == null)
            {
                genre2 = new Genre
                {
                    Name = updateBookDta.Genre
                };
                dbContext.Genres.Add(genre2);
                dbContext.SaveChanges();
            }

            book2.Bookd = updateBookDta.Bookd;
            book2.Prize = updateBookDta.Prize;
            book2.AuthorId = author2.Id;
            book2.GenreId = genre2.Id;

            dbContext.SaveChanges();

            return Ok(new
            {
                book2.Id,
                book2.Bookd,
                Author = author2.Name,
                Genre = genre2.Name,
                book2.Prize
            });
        }


        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteBook(Guid id)
        {
            var book3 = dbContext.Books.Find(id);

            if (book3 is null)
            {
                return NotFound();
            }
            dbContext.Books.Remove(book3);
            dbContext.SaveChanges();

            return Ok();
        }

        // POST: api/Books
        [HttpPost]
        public IActionResult AddBook(AddBookDta addBookDta)
        {
            var author1 = dbContext.Authors.FirstOrDefault(a=>a.Name == addBookDta.Author_Name);
            
            if (author1 is null)
            {
                author1 = new BookManagement.Models.Entities.Author
                {
                    Name = addBookDta.Author_Name
                };
                dbContext.Authors.Add(author1);
                dbContext.SaveChanges();
            }

            var genre1 = dbContext.Genres.FirstOrDefault(g => g.Name == addBookDta.Genre);

            if (genre1 is null)
            {
                genre1 = new BookManagement.Models.Entities.Genre
                {
                    Name = addBookDta.Genre
                };
                dbContext.Genres.Add(genre1);
                dbContext.SaveChanges();
            }

            var bookEntity = new Book
            {
                Bookd = addBookDta.Bookd,
                AuthorId = author1.Id,
                Prize = addBookDta.Prize,
                GenreId = genre1.Id
            };

            dbContext.Books.Add(bookEntity);
            dbContext.SaveChanges();

            return Ok(new
            {
                bookEntity.Id,
                bookEntity.Bookd,
                Author = author1.Name,
                Genre = genre1.Name,
                bookEntity.Prize
            });
        }
    }
}
