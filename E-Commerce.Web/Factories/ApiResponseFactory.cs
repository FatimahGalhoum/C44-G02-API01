using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
        {
            var errors = actionContext.ModelState.Where(e => e.Value.Errors.Count > 0)
                    .ToDictionary(x => x.Key, x => x.Value.Errors.Select(v => v.ErrorMessage).ToArray());

            var problem = new ProblemDetails()
            {
                Title = "Validation Errors",
                Detail = "One or More Validation Errors Occurred",
                Status = StatusCodes.Status400BadRequest,
                Extensions = { { "Errors", errors } }

            };
            return new BadRequestObjectResult(problem);
        }
    }
}
