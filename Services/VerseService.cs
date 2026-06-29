/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Services - VerseService Class
 * 6/28/2026
 */
using BibleVerse.Models;

namespace BibleVerse.Services
{
    /// <summary>
    /// Handles business logic between controller and DAO, including mapping raw data to formatted ViewModels
    /// </summary>
    public class VerseService : IVerseService
    {
        
        private readonly IVerseDAO _verseDAO;
        private readonly IVerseMapper _mapper;

        /// <summary>
        /// Initializes VerseService with injected VerseDAO and VerseMapper dependencies
        /// </summary>
        /// <param name="verseDAO"></param>
        /// <param name="mapper"></param>
        public VerseService(IVerseDAO verseDAO, IVerseMapper mapper)
        {
            _verseDAO = verseDAO;
            this._mapper = mapper;
        }
        /// <summary>
        /// Get all Books 
        /// </summary>
        /// <returns>A list of all books</returns>
        public async Task<List<BookModel>> GetAllBooks()
        {
            return await Task.FromResult(_verseDAO.GetAllBooks());
        }
        /// <summary>
        /// Gets verses by user input selections
        /// </summary>
        /// <param name="bookId">Id of the book to search within</param>
        /// <param name="chapter">Id of the chapter to search within</param>
        /// <param name="verse">Verse bumber to retrieve</param>
        /// <returns></returns>
        public async Task<VerseViewModel> GetVerseByReference(int bookId, int chapter, int verse)
        {
            var raw = await Task.FromResult(_verseDAO.GetVerseByReference(bookId, chapter, verse));
            if (raw == null) return null;
            return _mapper.ToViewModel(_mapper.ToDTO(raw));
        }
        /// <summary>
        /// Searches verses by keyword and testament selection
        /// </summary>
        /// <param name="searchFor"></param>
        /// <returns>Listl of referenced verse or null if not found</returns>
        public async Task<List<VerseViewModel>> SearchVerses(SearchFor searchFor)
        {
            var raw = await Task.FromResult(_verseDAO.SearchVerses(searchFor));
            return raw.Select(v => _mapper.ToViewModel(_mapper.ToDTO(v))).ToList();
        }
        /// <summary>
        /// Gers a verse by its unique identifier
        /// </summary>
        /// <param name="id"></param>
        /// <returns>VerseVieWModel of selected verse or null if not found</returns>
        public async Task<VerseViewModel> GetVerseById(int id)
        {
            var raw = await Task.FromResult(_verseDAO.GetVerseById(id));
            if (raw == null) return null;
            return _mapper.ToViewModel(_mapper.ToDTO(raw));
        }
        /// <summary>
        /// Gets all chapters for a selected book
        /// </summary>
        /// <param name="bookId">Id of book to retreive chapters for</param>
        /// <returns>List of chapter numbers the selected book</returns>
        public async Task<List<int>> GetChaptersByBook(int bookId)
        {
            return await Task.FromResult(_verseDAO.GetChaptersByBook(bookId));
        }
        /// <summary>
        /// \Adds a new comment to a verse in the database
        /// </summary>
        /// <param name="comment">CommentModel containing comment data to add</param>
        /// <returns></returns>
        public async Task AddComment(CommentModel comment)
        {
            await Task.Run(() => _verseDAO.AddComment(comment));
        }
        /// <summary>
        /// Gets all comments associated with a specific verse
        /// </summary>
        /// <param name="verseId">Id of the verse to retrieve comments for</param>
        /// <returns>List of comments associated with the given verse ID</returns>
        public async Task<List<CommentModel>> GetCommentsByVerse(int verseId)
        {
            return await Task.FromResult(_verseDAO.GetCommentsByVerse(verseId));
        }
    }
}
