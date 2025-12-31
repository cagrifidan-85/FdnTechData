using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public enum StateType
    {
        
        Idle = 0,
        Cutting = 1,
        OnAlarm = 2,
        DriveOff = 3,   
        Off=4,
        EmergencyStop = 5
    }

    public class State : IEntity
    {[Key]
        public int Id { get; set; }
        [Required]
        public String Name { get; set; }
        [Required]
        public int StateType { get; set; }
    }
}
