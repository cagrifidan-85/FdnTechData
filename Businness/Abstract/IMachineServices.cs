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
    public interface IMachineServices
    {
        Task<IDataResult<List<Machine>>> GetList(PaginationFilter paginationFilter);

        Task<IDataResult<Machine>> GetBySerialNumber(string SerialNo);

        Task<Machine> Add(object machine);
        Task<Machine> Update(Machine machine);
    }
}
