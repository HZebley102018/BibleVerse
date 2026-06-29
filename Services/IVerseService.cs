/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Services - IVerseService Interface
 * 6/28/2026
 */
using BibleVerse.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibleVerse.Services
{
    /// <summary>
    /// Defines required operations for Verse service classes
    /// Handles business logic between controller and DAO, including mapping raw data to formatted ViewModels
    /// </summary>
    public interface IVerseService
    {
        /// <summary>
        /// Get all Books 
        /// </summary>
        /// <returns>A list of all books</returns>
        Task<List<BookModel>> GetAllBooks();
        /// <summary>
        /// Gets verses by user input selections
        /// </summary>
        /// <param name="bookId">Id of the book to search within</param>
        /// <param name="chapter">Id of the chapter to search within</param>
        /// <param name="verse">Verse bumber to retrieve</param>
        /// <returns></returns>
        Task<VerseViewModel> GetVerseByReference(int bookId, int chapter, int verse);
        /// <summary>
        /// Searches verses by keyword and testament selection
        /// </summary>
        /// <param name="searchFor"></param>
        /// <returns>VerseViewModel of referenced verse or null if not found</returns>
        Task<List<VerseViewModel>> SearchVerses(SearchFor searchFor);
        /// <summary>
        /// Gers a verse by its unique identifier
        /// </summary>
        /// <param name="id"></param>
        /// <returns>VerseVieWModel of selected verse or null if not found</returns>
        Task<VerseViewModel> GetVerseById(int id);
        /// <summary>
        /// Gets all chapters for a selected book
        /// </summary>
        /// <param name="bookId"></param>
        /// <returns>List of chapter numbers the selected book</returns>
        Task<List<int>> GetChaptersByBook(int bookId);
        /// <summary>
        /// \Adds a new comment to a verse in the database
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        Task AddComment(CommentModel comment);
        /// <summary>
        /// Gets all comments associated with a specific verse
        /// </summary>
        /// <param name="verseId"></param>
        /// <returns>List of comments associated with the given verse ID</returns>
        Task<List<CommentModel>> GetCommentsByVerse(int verseId);
    }
}
