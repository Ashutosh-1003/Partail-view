using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;

namespace Partail_view
{
    public class CustomHandleErrorAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            // Log the exception here if needed

            // Build a ViewResult that points to your Error view
            var result = new ViewResult { ViewName = "Error" };

            // Ensure response is reset and return 500
            context.HttpContext.Response.Clear();
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

            // If the request expects JSON (API/AJAX), return a ProblemDetails JSON response
            var accept = context.HttpContext.Request.Headers[Microsoft.Net.Http.Headers.HeaderNames.Accept].ToString();
            var isAjax = string.Equals(context.HttpContext.Request.Headers["X-Requested-With"], "XMLHttpRequest", System.StringComparison.OrdinalIgnoreCase);
            var wantsJson = !string.IsNullOrEmpty(accept) && accept.IndexOf("application/json", System.StringComparison.OrdinalIgnoreCase) >= 0;

            if (isAjax || wantsJson)
            {
                var problem = new ProblemDetails
                {
                    Title = "An error occurred while processing your request.",
                    Status = StatusCodes.Status500InternalServerError
                };

                // In Development show detail, in Production avoid leaking internals
                //if (env != null && env.EnvironmentName == "Development")
                //{
                //    problem.Detail = context.Exception.ToString();
                //}

                context.Result = new ObjectResult(problem) { StatusCode = StatusCodes.Status500InternalServerError };
                context.ExceptionHandled = true;
                return;
            }

            // For regular MVC requests, show a friendly Error view.
            //var result = new ViewResult { ViewName = "Error" };

            //// Pass minimal error info to the view; avoid exposing full exception in Production
            //if (env != null && env.EnvironmentName == "Development")
            //{
            //    result.ViewData["Exception"] = context.Exception; // show full exception in development
            //}
            //else
            //{
            //    result.ViewData["Exception"] = null; // or a friendly message
            //    result.ViewData["ErrorMessage"] = "An unexpected error occurred. Please try again later.";
            //}

            //context.Result = result;
            //context.ExceptionHandled = true;
        }
    }
}
