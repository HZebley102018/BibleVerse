/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - IUserManager Interface
 * 6/28/2026
 */
namespace BibleVerse.Models
{
    /// <summary>
    /// Defines required operations for user manager classes
    /// Allows the project to switch between different user storage options
    /// </summary>
    public interface IUserManager
    {
        /// <summary>
        /// Gets all users in the system
        /// </summary>
        /// <returns>List of all users</returns>
        public List<UserModel> GetAllUsers();
        /// <summary>
        /// Gets a user by the user's ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Matching user or null if no user found</returns>
        public UserModel GetUserById(int id);
        /// <summary>
        /// Adds new user to system
        /// </summary>
        /// <param name="user"></param>
        /// <returns>New user's ID</returns>
        public int AddUser(UserModel user); 
        /// <summary>
        /// Deletes user from the system
        /// </summary>
        /// <param name="user"></param>
        public void DeleteUser(UserModel user); 
        /// <summary>
        /// Updates a user's information in the system
        /// </summary>
        /// <param name="user"></param>
        public void UpdateUser(UserModel user); 
        /// <summary>
        /// Checks the user's credentials for login validation
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>User ID or -1 if invalid</returns>
        public int CheckCredentials(string username, string password); 
    }
}
