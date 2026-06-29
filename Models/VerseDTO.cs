/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - VerseDTO Class
 * 6/28/26
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Data Transfer object for Verse data. Adds formatted reference string to the raw verse data
    /// before passing to the VerseViewModel
    /// </summary>
    public class VerseDTO
    {
        /// <summary>
        /// Unique Identifier for Verse DTO
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Book name of the book the verse belongs to in the Bible
        /// </summary>
        public string BookName { get; set; }
        /// <summary>
        /// Chapter within the book the verse belongs to in the Bible
        /// </summary>
        public int Chapter { get; set; }
        /// <summary>
        /// Verse number of the verse within the chapter 
        /// </summary>
        public int Verse { get; set; }
        /// <summary>
        /// Full text of the vers
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// Formatted reference string combining Book, Chapter and Verse (i.e "Genesis 1:1")
        /// </summary>
        public string Reference { get; set; }
    }
}
