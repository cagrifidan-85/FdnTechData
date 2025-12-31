using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class PlasmaWork : ITransactions
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int Lid { get; set; }
        public string ProgramName { get; set; }
        public string Material { get; set; }
        public float Thickness { get; set; }
        public DateTime ProgramStart { get; set; }
        public DateTime ProgramFinish { get; set; }
       
    }
}
