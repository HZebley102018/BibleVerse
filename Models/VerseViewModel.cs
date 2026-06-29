/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - VerseViewModel Class
 * 6/28/26
 */

using System.ComponentModel.DataAnnotations;
namespace BibleVerse.Models
{
    /// <summary>
    /// ViewModel for all verse-related views. 
    /// Handles verse display. keyword search, reference lookup, and comment functions.
    /// </summary>
    public class VerseViewModel
    {
        /// <summary>
        /// Unique identifier for the verse
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Name of the book the verse belongs to
        /// </summary>
        [Required]
        public string BookName { get; set; }
        /// <summary>
        /// Number of the chapter the verse belongs to
        /// </summary>
        [Required]
        public int Chapter { get; set; }
        /// <summary>
        /// Number of the verse within the chapter
        /// </summary>
        [Required]
        public int Verse { get; set; }
        /// <summary>
        /// Full text of the verse
        /// </summary>
        [Required]
        public string Text { get; set; }
        /// <summary>
        /// Formatted reference string of the verse
        /// </summary>
        [Required]
        public string Reference { get; set; }
        //-----------------------------------KEYWORD SEARCHING----------------------------------------------
        /// <summary>
        /// SearchTerm input by the user when searching by keyword
        /// </summary>
        public string SearchTerm { get; set; }
        /// <summary>
        /// Option of Testament selected by user when searching by keyword
        /// </summary>
        public bool OldTestament { get; set; }
        /// <summary>
        /// Option of Testament selected by user when searching by keyword
        /// </summary>
        public bool NewTestament { get; set; }
        //-----------------------------------REFERENCE SEARCHING---------------------------------------------
        /// <summary>
        /// Number of Book selected by user
        /// </summary>
        public int SelectedBookId { get; set; }
        /// <summary>
        /// number of chapter selected by user
        /// </summary>
        public int SelectedChapter { get; set; }
        /// <summary>
        /// Verse selected by user 
        /// </summary>
        public int SelectedVerse { get; set; }
        //----------------------------------DROPDOWN DATA---------------------------------------------------
        /// <summary>
        /// List of all books available from dropdown
        /// </summary>
        public List<BookModel> Books { get; set; }
        /// <summary>
        /// List of all chapters available for selected book 
        /// </summary>
        public List<int> Chapters { get; set; }
        //---------------------------------RESULTS----------------------------------------------------------
        /// <summary>
        /// List of results returned by search
        /// </summary>
        public List<VerseViewModel> Results { get; set; }
        //---------------------------------COMMENTS--------------------------------------------------------
        /// <summary>
        /// Lists of comments associated with displayed verse
        /// </summary>
        public List<CommentModel> Comments { get; set; }
        /// <summary>
        /// Get or Set new comment created by user. Holds the text of a new comment being submitted by the user
        /// </summary>
        public string NewComment { get; set; }

        /// <summary>
        /// Initializes lists and sets Old Testament and New Testament checkboxes to true by default
        /// </summary>
        public VerseViewModel()
        {
            Results = new List<VerseViewModel>();
            Books = new List<BookModel>();
            Chapters = new List<int>();
            OldTestament = true;
            NewTestament = true;
            Comments = new List<CommentModel>();
        }
    }
}
