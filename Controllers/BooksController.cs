using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _bookRepository;
        private readonly IGenericRepository<Author> _authorRepository;
        private readonly IGenericRepository<Genre> _genreRepository;

        public BooksController(IBookRepository bookRepository,
                               IGenericRepository<Author> authorRepository,
                               IGenericRepository<Genre> genreRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _genreRepository = genreRepository;
        }
        

        public async Task<IActionResult> Index()
        {
            var books = await _bookRepository.GetAllWithDetailsAsync();
            return View(books);
        }

        public async Task<IActionResult> CreateOrEdit()
        {
            ViewBag.Authors = await _authorRepository.GetAllAsync();
            ViewBag.Genres = await _genreRepository.GetAllAsync();
            return PartialView("_CreateOrEdit", new Book());
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(Book book)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = await _authorRepository.GetAllAsync();
                ViewBag.Genres = await _genreRepository.GetAllAsync();
                return PartialView("_CreateOrEdit", book);
            }

            if (book.BookId == 0)
                await _bookRepository.AddAsync(book);
            else
                await _bookRepository.UpdateAsync(book);

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _bookRepository.DeleteAsync(id);
            return Json(new { success = true });
        }
    }
}
