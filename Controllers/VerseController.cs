/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Controllers - VerseController Class
 * 6/28/2026
 */
using BibleVerse.Models;
using BibleVerse.Services;
using Microsoft.AspNetCore.Mvc;
using BibleVerse.Filters;

namespace BibleVerse.Controllers

{
    /// <summary>
    /// HAndles Verse searching, details and comments
    /// </summary>
    [SessionCheckFilter] //Actions only available if logged in.
    public class VerseController : Controller
    {
        /// <summary>
        /// Interface references 
        /// </summary>
        private readonly ILogger<VerseController> _logger;
        private readonly IVerseService _verseService;

        /// <summary>
        /// constructor injection
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="verseService"></param>
        public VerseController(ILogger<VerseController> logger, IVerseService verseService)
        {
            _logger = logger;
            _verseService = verseService;
        }

        /// <summary>
        /// Displays the keyword search by page 
        /// </summary>
        /// <returns>Keyword searcg view with populated book list</returns>
        public async Task<IActionResult> Index()
        {
            VerseViewModel model = new VerseViewModel();
            model.Books = await _verseService.GetAllBooks();
            return View(model);
        }
        /// <summary>
        /// Displays the searcg by reference page
        /// </summary>
        /// <returns>Reference search vew with poulated book list</returns>
        public async Task<IActionResult> Reference()
        {
            VerseViewModel model = new VerseViewModel();
            model.Books = await _verseService.GetAllBooks();
            return View(model);
        }
        /// <summary>
        /// AJAX partial page update to return chapters when a book is selected
        /// </summary>
        /// <param name="bookId">ID of selected book </param>
        /// <returns>JSON list of chapter numbers for selected book </returns>
        [HttpGet]
        public async Task<JsonResult> GetChapters(int bookId)
        {
            List<int> chapters = await _verseService.GetChaptersByBook(bookId);
            return Json(chapters);
        }
        /// <summary>
        /// Test method for database success or failure 
        /// </summary>
        /// <returns>JSON list of verses</returns>
        public async Task<IActionResult> TestVerses()
        {
            SearchFor searchFor = new SearchFor
            {
                SearchTerm = "God",
                OldTestament = true,
                NewTestament = true
            };

            var verses = await _verseService.SearchVerses(searchFor);
            return Json(verses.Take(10)); // just first 10 results
        }
        /// <summary>
        /// Takes the users input and returns Index with results
        /// </summary>
        /// <param name="model">VerseViewModel containing search term and testament selection</param>
        /// <returns>Index View with search results</returns>
        [HttpPost]
        public async Task<IActionResult> SearchByKeyword(VerseViewModel model)
        {
            model.Books = await _verseService.GetAllBooks();

            SearchFor searchFor = new SearchFor
            {
                SearchTerm = model.SearchTerm,
                OldTestament = model.OldTestament,
                NewTestament = model.NewTestament
            };

            model.Results = await _verseService.SearchVerses(searchFor);
            return View("Index", model);
        }
        /// <summary>
        /// Takes the users selections and returns Index with search results
        /// </summary>
        /// <param name="model">VerseViewModel containing book , chapter and verse selections</param>
        /// <returns>Index View with results</returns>
        [HttpPost]
        public async Task<IActionResult> SearchByReference(VerseViewModel model)
        {
            model.Books = await _verseService.GetAllBooks();
            model.Chapters = await _verseService.GetChaptersByBook(model.SelectedBookId);

            VerseViewModel verse = await _verseService.GetVerseByReference(
                model.SelectedBookId,
                model.SelectedChapter,
                model.SelectedVerse
            );

            if (verse != null)
                model.Results = new List<VerseViewModel> { verse };

            return View("Index", model);
        }
        /// <summary>
        /// Returns a verse's detail page by given ID
        /// </summary>
        /// <param name="id">ID of chosen verse</param>
        /// <returns>Verse detail view with comments or 404 if not found </returns>
        public async Task<IActionResult> Details(int id)
        {
            VerseViewModel verse = await _verseService.GetVerseById(id);
            if (verse == null) return NotFound();
            verse.Comments = await _verseService.GetCommentsByVerse(id);
            return View(verse);
        }
        /// <summary>
        ///Performs a partial page update to add a comment after session check validation
        /// </summary>
        /// <param name="model">VerseViewModel containing new comment text and verse ID</param>
        /// <returns>Redirects to details page where comment is saved. </returns>
        [HttpPost]
        public async Task<IActionResult> AddComment(VerseViewModel model)
        {
            string userJson = HttpContext.Session.GetString("User");
            if (userJson == null)
                return RedirectToAction("Index", "User");

            UserModel user = ServiceStack.Text.JsonSerializer
                .DeserializeFromString<UserModel>(userJson);

            CommentModel comment = new CommentModel
            {
                UserId = user.Id,
                VerseId = model.Id,
                CommentText = model.NewComment,
                CreatedAt = DateTime.Now
            };

            await _verseService.AddComment(comment);
            return RedirectToAction("Details", new { id = model.Id });
        }
    }
}
