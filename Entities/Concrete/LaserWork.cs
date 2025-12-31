using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class LaserWork : ITransactions
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int Lid { get; set; }
        public bool Completed { get; set; }
        public string ProgramName { get; set; }
        public string Material{ get; set; }
        public float Thickness { get; set; }
        public string GasType { get; set; }
        public string NozzleType { get; set; }
        public int TotalPart { get; set; }
        public int TotalContour { get; set; }
        public int TotalDuration { get; set; }
        public DateTime ProgramStart { get; set; }
        public DateTime ProgramFinish { get; set; }
        public int EmissionStart { get; set; }
        public int EmissionFinish { get; set; }
        public string ProgramGuid { get; set; }
        public string GroupGuid { get; set; }

    }
}
