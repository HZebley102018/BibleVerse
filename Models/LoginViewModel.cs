/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - LoginViewModel Class
 * 6/28/26
 */
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace BibleVerse.Models
{
    /// <summary>
    /// Represents the login form data entered by user. 
    /// This class is used to pass the username and password from the View to the Controller
    /// </summary>
    public class LoginViewModel
    {
        //Gets or sets the username entered by the user on the login form 
        [Required]
        [DisplayName("Enter your username")]
        public string Username { get; set; }
        //Gets or sets the password entered by the user on the login form 
        [Required]
        [DataType(DataType.Password)]
        [DisplayName("Enter your password")]
        public string Password { get; set; }
    }
}
