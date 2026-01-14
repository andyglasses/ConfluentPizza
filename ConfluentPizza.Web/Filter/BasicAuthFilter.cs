using ConfluentPizza.Web.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ConfluentPizza.Web.Filter;

public class BasicAuthFilter : IPageFilter
{
    public void OnPageHandlerSelected(PageHandlerSelectedContext context)
    {
        if (context.HandlerInstance is AuthedBasePageModel)
        {
            if(context.HttpContext.Session.GetString("Username") == null)
            {
                context.HttpContext.Response.Redirect("/login");
            }
        }
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
       
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context)
    {
        
    }
}
