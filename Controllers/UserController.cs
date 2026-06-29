/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Controllers - UserController Class
 * 6/28/2026
 */
using Microsoft.AspNetCore.Mvc;
using BibleVerse.Models;
using BibleVerse.Filters;

namespace BibleVerse.Controllers
{   
    /// <summary>
    /// Handles user registration. login, logout, session storage and restricted page access. 
    /// This controller connects the Views to the user data manager. 
    /// </summary>
    public class UserController : Controller
    {
        /// <summary>
        /// Interface reference to user data manager - allows swapping between implementations without changing controller code 
        /// </summary>
        private IUserManager users;

        /// <summary>
        /// constructor injection
        /// </summary>
        /// <param name="userManager"></param>
        public UserController(IUserManager userManager)
        {
            users = userManager;
        }
        /// <summary>
        /// Displays the login page
        /// </summary>
        /// <returns>Login View</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Displays the registration page
        /// </summary>
        /// <returns>Register View</returns>
        public IActionResult Register()
        {
            return View(new RegisterViewModel());

        }
        /// <summary>
        /// Processes the registration form submitted by the user
        /// </summary>
        /// <param name="registerViewModel">User information enetered in the registration form</param>
        /// <returns>Login View if successful, error validation if unsuccessful</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessRegister(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", registerViewModel);
            }

            UserModel user = new UserModel();
            user.Username = registerViewModel.Username;
            user.Email = registerViewModel.Email;
            user.SetPassword(registerViewModel.Password);

            
            users.AddUser(user);
         
            return View("Index");
        }
        /// <summary>
        /// Processes the login form submitted by user
        /// </summary>
        /// <param name="loginViewModel">Login information entered by the user</param>
        /// <returns>A successpage if login is valid, or failure page if login fails</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessLogin(LoginViewModel loginViewModel)
        {
            var result = users.CheckCredentials(loginViewModel.Username, loginViewModel.Password);

            if (result > 0)
            {
                var user = users.GetUserById(result);
                //serializer user to JSON for session storage
                string userJson = ServiceStack.Text.JsonSerializer.SerializeToString(user);
                //store in session 
                HttpContext.Session.SetString("User", userJson);
                return View("LoginSuccess", user);
            }
            else
            {
                return View("LoginFailure");
            }
        }
        /// <summary>
        /// Displays the BibleVerse search view. Requires an active session to access. 
        /// </summary>
        /// <returns>Keyword Bible Verse search view</returns>
        [SessionCheckFilter]
        public IActionResult MembersOnly()
        {
            return View();
        }
        /// <summary>
        /// Logs user out by removing session data. 
        /// </summary>
        /// <returns>Login Page</returns>
        [SessionCheckFilter]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("User");
            return View("Index");
        }
    }
}
