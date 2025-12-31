using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IMachineStateServices
    {
        Task<IDataResult<List<MachineState>>> GetList(PaginationFilter paginationFilter);

        Task<IDataResult<List<MachineState>>> GetByID(int? Id);

        Task<IDataResult<MachineState>> Add(MachineState machineState);
    }
}
