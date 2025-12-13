using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;

namespace BookStore.Presentation.ActionFilters
{
    public class ValidateMediaTypeAttirubute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var acceptHeader = context.HttpContext
                .Request
                .Headers.ContainsKey("Accept");

            if (!acceptHeader)
            {
                context.Result = new BadRequestObjectResult("Accept Header is missing!!");
                return;
            }

            var acceptMediaType = context.HttpContext
                .Request
                .Headers["Accept"]
                .FirstOrDefault();
            if (!MediaTypeHeaderValue.TryParse(acceptMediaType, out MediaTypeHeaderValue? outMediaTypeHeader))
            {
                context.Result = new BadRequestObjectResult("Media Type not President. Please add Accept Header with required media type");
                return;
            }
            context.HttpContext.Items.Add("AcceptHeaderMediaType", outMediaTypeHeader);

        }
    }
}
