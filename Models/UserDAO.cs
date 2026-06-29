/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - UserDAO class
 * 6/28/26
 */

using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BibleVerse.Models
{
    /// <summary>
    /// This class is used to access stored user data in the database
    /// </summary>
    public class UserDAO : IUserManager
    {
        private string _connectionString;

        public UserDAO()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            _connectionString = config.GetConnectionString("DefaultConnection");
        }
        /// <summary>
        /// Adds a user to the database
        /// </summary>
        /// <param name="user"></param>
        /// <returns>New user's ID</returns>
        public int AddUser(UserModel user)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO Users (Username, Email, PasswordHash, Salt)
                    VALUES (@Username, @Email, @PasswordHash, @Salt);
                    SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    command.Parameters.AddWithValue("@Salt", user.Salt);

                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
        }
        /// <summary>
        /// Checks provided login information against database for validation
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns>User ID or -1 if invalid</returns>
        public int CheckCredentials(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                
                string query = "SELECT * FROM Users WHERE Username = @Username";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                SqlDataReader reader = command.ExecuteReader();
                
                if (reader.Read())
                {
                    UserModel user = new UserModel()
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Username = reader.GetString(reader.GetOrdinal("Username")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Salt = reader.GetString(reader.GetOrdinal("Salt"))
                    };
                    bool valid = user.VerifyPassword(password);
                    if (valid == true)
                    {
                        return user.Id;

                    }
                    else
                    {
                        return -1; 
                    }
                }

                return -1; 
            }
        }
        /// <summary>
        /// Deletes user from database
        /// </summary>
        /// <param name="user"></param>
        public void DeleteUser(UserModel user)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", user.Id);
                command.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// Gets all users from the database
        /// </summary>
        /// <returns>List of all users in database</returns>
        public List<UserModel> GetAllUsers()
        {
            List<UserModel> users = new List<UserModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Users";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    UserModel user = new UserModel()
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Username = reader.GetString(reader.GetOrdinal("Username")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Salt = reader.GetString(reader.GetOrdinal("Salt"))
                    };
                    users.Add(user);
                }
            }
            return users;
        }
        /// <summary>
        /// Gets a user from the database given a user ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Found user or null if no user found</returns>
        public UserModel GetUserById(int id)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ID", id);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    UserModel user = new UserModel
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Username = reader.GetString(reader.GetOrdinal("Username")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Salt = reader.GetString(reader.GetOrdinal("Salt"))
                    };
                    return user; 
                }
            }
            return null; 
        }
        /// <summary>
        /// Updates a user in the database
        /// </summary>
        /// <param name="user"></param>
        public void UpdateUser(UserModel user)
        {
            int id = user.Id;
            UserModel found = GetUserById(id);
            if (found != null)
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    String query = @"
                        UPDATE Users
                        SET Username = @Username, Email = @Email, PasswordHash = @PasswordHash, Salt = @Salt
                        WHERE Id = @Id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    command.Parameters.AddWithValue("@Salt", user.Salt);
                    command.Parameters.AddWithValue("@Id", user.Id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
