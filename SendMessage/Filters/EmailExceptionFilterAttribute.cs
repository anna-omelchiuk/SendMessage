using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace SendMessage.Filters
{
    public class EmailExceptionFilterAttribute : Attribute, IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
            {
                ["Message"] = context.Exception.Message,
                ["Action"] = context.ActionDescriptor.DisplayName
            };

            context.Result = new ViewResult
            {
                ViewName = "Error",
                ViewData = viewData
            };
            context.ExceptionHandled = true;
        }
    }
}
