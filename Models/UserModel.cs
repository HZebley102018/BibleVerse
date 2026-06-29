/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - UserModel Class
 * 6/28/26
 */

using BCrypt.Net;

namespace BibleVerse.Models
{
    public class UserModel
    {
        /// <summary>
        /// Get or Set user Id from database
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Get or set user's username
        /// </summary>
        public string Username { get; set; }
        /// <summary>
        ///Get or set user's email
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// Get or set user's salted and hashed password saved in database
        /// </summary>
        public string PasswordHash { get; set; }
        /// <summary>
        /// Get or set salt for password 
        /// </summary>
        public string Salt { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public UserModel() { }
        /// <summary>
        /// Creates a UserModel with all properties set
        /// </summary>
        /// <param name="id"></param>
        /// <param name="username"></param>
        /// <param name="email"></param>
        /// <param name="passwordHash"></param>
        /// <param name="salt"></param>

        public UserModel(int id, string username, string email, string passwordHash, string salt)
        {
            this.Id = id;
            this.Username = username;
            this.Email = email;
            this.PasswordHash = passwordHash;
            this.Salt = salt;
        }
        /// <summary>
        /// Creates a salt and hashed password from plain text password
        /// </summary>
        /// <param name="password"></param>
        public void SetPassword(string password)
        {
            Salt = BCrypt.Net.BCrypt.GenerateSalt();
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, Salt);
        }

        /// <summary>
        /// Verifies whether entered password matches stored hashed password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        internal bool VerifyPassword(string password)
        {
            return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
        }
    }
}
