/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Services - IVerseDAO Interface
 * 6/28/2026
 */
using BibleVerse.Models;

namespace BibleVerse.Services
{
    /// <summary>
    /// Defines required operations for verse manager classes
    /// Allows the project to switch vetween diffrent data storage implementations
    /// </summary>
    public interface IVerseDAO
    {
        /// <summary>
        /// Gets all books in the system
        /// </summary>
        /// <returns>List of all books</returns>
        List<BookModel> GetAllBooks();
        /// <summary>
        /// Gets Verse by Reference selections
        /// </summary>
        /// <param name="bookId">ID f the book to search</param>
        /// <param name="chapter">ID of the chapter to search</param>
        /// <param name="verse">ID of the verse to retrieve</param>
        /// <returns>VerseViewModel of referenced verse</returns>
        VerseViewModel GetVerseByReference(int bookId, int chapter, int verse);
        /// <summary>
        /// Gets verse by search term
        /// </summary>
        /// <param name="searchFor"></param>
        /// <returns>List of VerseViewModels of returned verses </returns>
        List<VerseViewModel> SearchVerses(SearchFor searchFor);
        /// <summary>
        /// Returns a VerseViewModel matching the ID or null if not found
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A single verse</returns>
        VerseViewModel GetVerseById(int id);
        /// <summary>
        /// Gets all chapters in a book
        /// </summary>
        /// <param name="bookId"></param>
        /// <returns>List of all chapter numbers within a book </returns>
        List<int> GetChaptersByBook(int bookId);
        /// <summary>
        /// Adds a new comment to a verse
        /// </summary>
        /// <param name="comment"></param>
        void AddComment(CommentModel comment);
        /// <summary>
        /// Returns a list of comments associated with a verse
        /// </summary>
        /// <param name="verseId"></param>
        /// <returns>List of comments associated with a specific verse</returns>
        List<CommentModel> GetCommentsByVerse(int verseId);
    }
}
