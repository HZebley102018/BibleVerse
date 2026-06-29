/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Services - VerseDAO Class
 * 6/28/2026
 */
using BibleVerse.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BibleVerse.Services
{
    /// <summary>
    /// This class is used to access stored verse data in the database
    /// </summary>
    public class VerseDAO : IVerseDAO
    {
        private string _connectionString;

        public VerseDAO(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        /// <summary>
        /// Gets all books in the system
        /// </summary>
        /// <returns>List of all books</returns>
        public List<BookModel> GetAllBooks()
        {
            List<BookModel> books = new List<BookModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM KJV_books";
                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BookModel book = new BookModel
                        {
                            Id = (int)reader["id"],
                            Name = (string)reader["name"]
                        };
                        books.Add(book);
                    }
                }
            }
            return books;
        }
        /// <summary>
        /// Gets Verse by Reference selections
        /// </summary>
        /// <param name="bookId">ID f the book to search</param>
        /// <param name="chapter">ID of the chapter to search</param>
        /// <param name="verse">ID of the verse to retrieve</param>
        /// <returns>VerseViewModel of referenced verse</returns>
        public VerseViewModel GetVerseByReference(int bookId, int chapter, int verse)
        {
            VerseViewModel result = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT v.id, v.chapter, v.verse, v.text, b.name 
                                FROM KJV_verses v 
                                JOIN KJV_books b ON v.book_id = b.id 
                                WHERE v.book_id = @BookId 
                                AND v.chapter = @Chapter 
                                AND v.verse = @Verse";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                cmd.Parameters.AddWithValue("@Chapter", chapter);
                cmd.Parameters.AddWithValue("@Verse", verse);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = new VerseViewModel
                        {
                            Id = (int)reader["id"],
                            BookName = (string)reader["name"],
                            Chapter = (int)reader["chapter"],
                            Verse = (int)reader["verse"],
                            Text = (string)reader["text"]
                        };
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// Gets verse by search term
        /// </summary>
        /// <param name="searchFor">Search criteria including search term and testament selection</param>
        /// <returns>List of VerseViewModels of returned verses </returns>
        public List<VerseViewModel> SearchVerses(SearchFor searchFor)
        {
            List<VerseViewModel> results = new List<VerseViewModel>();

            string testament = "";
            if (searchFor.OldTestament && !searchFor.NewTestament)
                testament = "AND v.book_id BETWEEN 1 AND 39";
            else if (!searchFor.OldTestament && searchFor.NewTestament)
                testament = "AND v.book_id BETWEEN 40 AND 66";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = $@"SELECT v.id, v.chapter, v.verse, v.text, b.name 
                                FROM KJV_verses v 
                                JOIN KJV_books b ON v.book_id = b.id 
                                WHERE v.text LIKE @SearchTerm 
                                {testament}";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchFor.SearchTerm + "%");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        VerseViewModel verse = new VerseViewModel
                        {
                            Id = (int)reader["id"],
                            BookName = (string)reader["name"],
                            Chapter = (int)reader["chapter"],
                            Verse = (int)reader["verse"],
                            Text = (string)reader["text"]
                        };
                        results.Add(verse);
                    }
                }
            }
            return results;
        }
        /// <summary>
        /// Returns a VerseViewModel matching the ID or null if not found
        /// </summary>
        /// <param name="id"></param>
        /// <returns>A single verse</returns>
        public VerseViewModel GetVerseById(int id)
        {
            VerseViewModel result = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT v.id, v.chapter, v.verse, v.text, b.name 
                                FROM KJV_verses v 
                                JOIN KJV_books b ON v.book_id = b.id 
                                WHERE v.id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        result = new VerseViewModel
                        {
                            Id = (int)reader["id"],
                            BookName = (string)reader["name"],
                            Chapter = (int)reader["chapter"],
                            Verse = (int)reader["verse"],
                            Text = (string)reader["text"]
                        };
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// Gets all chapters in a book
        /// </summary>
        /// <param name="bookId">Id of the book to retrieve chapters for</param>
        /// <returns>List of all chapter numbers within a book </returns>
        public List<int> GetChaptersByBook(int bookId)
        {
            List<int> chapters = new List<int>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT DISTINCT chapter FROM KJV_verses WHERE book_id = @BookId ORDER BY chapter";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        chapters.Add((int)reader["chapter"]);
                    }
                }
            }
            return chapters;
        }
        /// <summary>
        /// Adds a new comment to a verse
        /// </summary>
        /// <param name="comment">CommentModel containing the comment data to insert</param>
        public void AddComment(CommentModel comment)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Comments (UserId, VerseId, CommentText, CreatedAt) 
                                VALUES (@UserId, @VerseId, @CommentText, @CreatedAt)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserId", comment.UserId);
                cmd.Parameters.AddWithValue("@VerseId", comment.VerseId);
                cmd.Parameters.AddWithValue("@CommentText", comment.CommentText);
                cmd.Parameters.AddWithValue("@CreatedAt", comment.CreatedAt);
                cmd.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// Returns a list of comments associated with a verse
        /// </summary>
        /// <param name="verseId">ID of the verse to retrieve comments for</param>
        /// <returns>List of comments associated with a specific verse</returns>
        public List<CommentModel> GetCommentsByVerse(int verseId)
        {
            List<CommentModel> comments = new List<CommentModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Comments WHERE VerseId = @VerseId ORDER BY CreatedAt DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@VerseId", verseId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CommentModel comment = new CommentModel
                        {
                            Id = (int)reader["Id"],
                            UserId = (int)reader["UserId"],
                            VerseId = (int)reader["VerseId"],
                            CommentText = (string)reader["CommentText"],
                            CreatedAt = (DateTime)reader["CreatedAt"]
                        };
                        comments.Add(comment);
                    }
                }
            }
            return comments;
        }
    }
}
