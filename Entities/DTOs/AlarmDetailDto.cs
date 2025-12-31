using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class AlarmDetailDto
    {
        // DTO Data Transformation Object  (Join vs. yaratmak için )
        public int AlarmID { get; set; }
        public string AlarmNO { get; set; }
        public string MachineNAME { get; set; }
    }
}
