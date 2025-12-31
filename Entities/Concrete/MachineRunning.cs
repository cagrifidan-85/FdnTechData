using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Concrete
{
    public class MachineRunning : IEntity
    {
        [Key]
        public int Id { get; set; }
        public int Lid { get; set; }
        public int MachineId { get; set; }
        public DateTime PowerOn { get; set; }
        public DateTime PowerOff { get; set; }
  
    }
}
