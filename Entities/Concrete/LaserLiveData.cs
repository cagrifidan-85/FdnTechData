using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class LaserLiveData : IEntity
    {
        [Key]
        public int Id { get; set; }

        public int MachineId { get; set; }
        public string HmiVersion { get; set; }
        public string DataAgentVersion { get; set; }
        public string AgentVersion { get; set; }
        public string Alarm { get; set; }
        public string ProgramName { get; set; }
        public string ActiveUserName { get; set; }
        public string ChannelStatus { get; set; }
        public string MachineStatus { get; set; }
        public string AutoCycle { get; set; }
        public string TotalPart { get; set; }
        public string TotalContour { get; set; }
        public string Power { get; set; }
        public string Speed { get; set; }
        public string Tasklist { get; set; }
        public string Percentage { get; set; }
        public string GroupGuid { get; set; }
        public string ProgramGuid { get; set; }
    }
}
