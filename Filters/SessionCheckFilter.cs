/*
 * CST-350: Programming in C# III
 * BibleVerse
 * Harlee Zebley
 * Filters - SessionCheckFilter Class
 *6/28/2026
 */
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BibleVerse.Filters
{
    /// <summary>
    /// Checks whether a user is logged in before allowing access to protected pages
    /// This filter redirects users to the login page when no session user exists. 
    /// </summary>
    public class SessionCheckFilter : ActionFilterAttribute
    {
        /// <summary>
        /// Runs begore a protected controller action executes
        /// This method chekcs the session for the logged-in user data 
        /// </summary>
        /// <param name="context">The current action execution context</param>
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //Check is user is logged in by looking for the User session variable 
            if (context.HttpContext.Session.GetString("User") == null)
            {
                //Redirect if no active session exists 
                context.Result = new RedirectResult("/User/Index");
            }
        }
    }
}
