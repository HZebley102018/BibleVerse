/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Models - RegisterViewModel Class
 * 6/28/26
 */
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BibleVerse.Models
{
    /// <summary>
    /// Represents the registration form data entered by user. 
    /// This class is used to pass the username, email, and password from the View to the Controller
    /// </summary>
    public class RegisterViewModel
    {
        //Get or set the username entered by the user on the registration form 
        [Required]
        [DisplayName("Enter a username:")]
        public string Username { get; set; }
        //Get or set the email address entered by the user on the registration form 
        [Required]
        [DisplayName("Enter an email address:")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        //Get or set the password entered by the user on the registration form 
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [DisplayName ("Enter a password")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter, and one number.")]
        public string Password { get; set; }
    }
}
