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
    public interface IPressBrakeServices
    {
        Task<IDataResult<List<PressBrakeWork>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<PressBrakeWork>>> GetFilteredList(string afterThisDateTime);
        Task<IDataResult<PressBrakeWork>> Add(PressBrakeWork PressBrakeWork);
        Task<IDataResult<PressBrakeWork>> Update(PressBrakeWork PressBrakeWork);
        Task<PressBrakeWork> IsExist(int mid, int id);
    }
}
