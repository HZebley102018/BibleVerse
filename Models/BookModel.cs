/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - BookModel Class
 * 6/28/2026
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Represents a book in the Bible
    /// </summary>
    public class BookModel
    {
        /// <summary>
        /// Unique identifier for a book in the Bible
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Name of a book in the Bible 
        /// </summary>
        public string Name { get; set; }
    }
}
