using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
   public interface IMachineRunningServices
    {
        Task<IDataResult<List<MachineRunning>>> GetList(PaginationFilter paginationFilter);

        Task<IDataResult<List<MachineRunning>>> GetFilteredList(string afterThisDateTime);

        Task<IDataResult<MachineRunning>> Add(MachineRunning machineRunning);

    }
}
