using Core.Entities;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities.Concrete
{
   public class Alarm:IEntity
    {
        [Key]
        public int Id { get; set; }
        public int Lid { get; set; }
        [Required]
        public int MachineId { get; set; }
        public int Number { get; set; }
        public DateTime Occured { get; set; }
        [MaxLength(1024)]
        public string LocalLanguage { get; set; }
        [MaxLength(1024)]
        public string TextLocal { get; set; }
        [MaxLength(1024)]
        public string TextEnglish { get; set; }
        public DateTime? Appeared { get; set; }
        public DateTime? Disappeared { get; set; }        
    }
}
