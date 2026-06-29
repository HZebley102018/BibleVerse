/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - CommentModel Class
 * 6/28/2026
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Represents a comment left on a verse entry 
    /// </summary>
    public class CommentModel
    {
        /// <summary>
        /// Unique identifier for a comment 
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// User id of the user who left the comment
        /// </summary>
        public int UserId { get; set; }
        /// <summary>
        /// Verst Id of the verse the comment applies to 
        /// </summary>
        public int VerseId { get; set; }
        /// <summary>
        /// Full text of the comment
        /// </summary>
        public string CommentText { get; set; }
        /// <summary>
        /// Timestamp of the time at which the comment was posted
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
