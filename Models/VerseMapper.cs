/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - VerseMapper
 * 6/28/2026
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Defines conversion operations between VerseViewModel and VerseDTO 
    /// Adds a formatted reference string (i.e. "Genesis 1:1") 
    /// </summary>
    public class VerseMapper : IVerseMapper
    {
        /// <summary>
        /// Converts from VerseViewModel to VerseDTO
        /// </summary>
        /// <param name="viewModel">The VerseViewModel to convert</param>
        /// <returns>VerseDTO woth formatted reference string added</returns>
        public VerseDTO ToDTO(VerseViewModel viewModel)
        {
            return new VerseDTO
            {
                Id = viewModel.Id,
                BookName = viewModel.BookName,
                Chapter = viewModel.Chapter,
                Verse = viewModel.Verse,
                Text = viewModel.Text,
                Reference = $"{viewModel.BookName} {viewModel.Chapter}:{viewModel.Verse}" //formatting
            };
        }
        /// <summary>
        /// Converts rom VerseDTO to VerseViewModel
        /// </summary>
        /// <param name="dto">The VerseDTO to convert</param>
        /// <returns>VerseViewModel ready to be passed to the View</returns>
        public VerseViewModel ToViewModel(VerseDTO dto)
        {
            return new VerseViewModel
            {
                Id = dto.Id,
                BookName = dto.BookName,
                Chapter = dto.Chapter,
                Verse = dto.Verse,
                Text = dto.Text,
                Reference = dto.Reference
            };
        }
    }
}
