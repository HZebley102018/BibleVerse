/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - VerseModel Class
 * 6/28/2026
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Represents a verse from the Bible 
    /// </summary>
    public class VerseModel
    {
        /// <summary>
        /// Get or set unique ID for the verse
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Get or set BookId the verse belongs to 
        /// </summary>
        public int BookId { get; set; }
        /// <summary>
        /// Get or set Chapter within the book 
        /// </summary>
        public int Chapter { get; set; }
        /// <summary>
        /// Get or set verse number within the chapter
        /// </summary>
        public int Verse { get; set; }
        /// <summary>
        /// Get or set full text of the verse
        /// </summary>
        public string Text { get; set; }

    }
}
