using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Extensions
{
    public class Logger
    {
        public int Id { get; set; }
        public string message { get; set; }
        public string location { get; set; }
        public int status { get; set; }
        public object data { get; set; }
    }
}
