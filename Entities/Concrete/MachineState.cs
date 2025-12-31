using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class MachineState : IEntity
    {
        [Key]
        public int Id { get; set; }
        public int Lid { get; set; }
        public int MachineId { get; set; }
        public DateTime Occured { get; set; }
        public int State { get; set; } = 0;
    }
}
