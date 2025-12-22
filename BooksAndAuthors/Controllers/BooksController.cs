using Microsoft.AspNetCore.Mvc;
using System.Globalization;
namespace BooksAndAuthors.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BooksController : ControllerBase

    {
        public class Book
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
        }

        public static List<Book> Books = new List<Book>()
            {
                new Book
                {
                    Id = 1,
                    Title = "Title 1"
                },
                new Book
                {
                    Id = 2,
                    Title = "Title 2"
                },
                new Book
                {
                    Id = 3,
                    Title = "Tilte3"
                }
            };

        [HttpGet]
        public List<Book> GetAll()
        {
            return Books;
        }
        [HttpDelete]
        public ActionResult RemoveItem([FromQuery] int id)
        {
            var item = Books.FirstOrDefault(x => x.Id == id);

            if (item == null)
                return NotFound();

            Books.Remove(item);

            return Ok();
        }

        [HttpPost]

        public ActionResult AddItem([FromBody] Book newBook)
        {
            Books.Add(newBook);
            return Created();
        }
        [HttpPut]
        public ActionResult UpdateItem([FromQuery] int id,[FromBody]Book updatedItem)
        {
            var index = Books.FindIndex(x => x.Id == id);
            if (index == -1)
                return NotFound();
            Books[index] = updatedItem;

            return Ok();

        }
    }
}
