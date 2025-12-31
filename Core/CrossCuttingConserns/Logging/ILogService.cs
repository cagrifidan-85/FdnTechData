using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.CrossCuttingConserns.Logging
{
    public interface ILogService
    {
        void WriteInformationLOG(string text);
        void WriteErrorLOG(Logger logger);
       
    }
}
