using Core.Extensions;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.CrossCuttingConserns.Logging
{
    public class LogManager : ILogService
    {
        

        public void WriteErrorLOG(Logger logger)
        {        
            Log.Error("Location: " + logger.location.ToString() + " " + "Message: " + logger.message.ToString() + " " + "Status: " + logger.status.ToString());
        }

        public void WriteInformationLOG(string text) => Log.Information(text);
    }
}
