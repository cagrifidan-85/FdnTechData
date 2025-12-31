using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Concrete
{
    public class Machine : IEntity
    {
        [Key]
        public int Id { get; set; }

        public string Family { get; set; }
        
        public string Name { get; set; }  

        [Required]
        public string SerialNumber { get; set; }
     
        public string IpAddress { get; set; }

        public string ActivationCode { get; set; }

        public string MachineUniqueId { get; set; }

        public string Model { get; set; }  
       
    
    }
}
