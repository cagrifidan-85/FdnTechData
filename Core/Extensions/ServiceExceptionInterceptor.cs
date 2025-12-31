
using Core.CrossCuttingConserns.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

using Newtonsoft.Json.Linq;


namespace Core.Extensions
{
    public class ServiceExceptionInterceptor : IExceptionFilter
    {
        ILogService _logService;       

        public ServiceExceptionInterceptor(ILogService logService) => _logService = logService;

        public void OnException(ExceptionContext context)
        {
            if (context == null)
            {
                throw new System.ArgumentNullException("context");
            }
            if (context.Exception != null)
            {

                var error = new Logger()
                {
                    status = (int)System.Net.HttpStatusCode.InternalServerError,
                    message = context.Exception.Message + context.Exception.InnerException ?? "Detail:" + context.Exception.InnerException.Message,
                    location = context.ActionDescriptor.DisplayName.ToString()
                                     
                };

                // log file yaz 
                _logService.WriteErrorLOG(error);

                context.ExceptionHandled = true;
                context.HttpContext.Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                context.Result = new JsonResult(error);

            }


        }


    }
}
