/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Services - SearchFor class
 * 6/28/26
 */
namespace BibleVerse.Services
{
    /// <summary>
    /// Holds the search criteria to pass from view to VerseService
    /// </summary>
    public class SearchFor
    {
        /// <summary>
        /// The search term entered by the user in the view
        /// </summary>
        public string SearchTerm { get; set; }
        /// <summary>
        /// The selection chosen by the user in the view. Includes books 1-39.
        /// </summary>
        public bool OldTestament { get; set; }
        /// <summary>
        /// The selection chosen by the user in the view. Includes books 40-66.
        /// </summary>
        public bool NewTestament { get; set; }

        /// <summary>
        /// Constructor setting Old Testament and New Testament to True as default - all verses included unless specified otherwise. 
        /// </summary>
        public SearchFor()
        {
            OldTestament = true;
            NewTestament = true;
        }
    }
}
