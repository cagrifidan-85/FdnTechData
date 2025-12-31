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
    public interface IPlasmaServices
    {
        Task<IDataResult<List<PlasmaWork>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<PlasmaWork>>> GetFilteredList(string afterThisDateTime);
        Task<IDataResult<PlasmaWork>> Add(PlasmaWork PlasmaWork);
        Task<IDataResult<PlasmaWork>> Update(PlasmaWork PlasmaWork);
        Task<PlasmaWork> IsExist(int mid, int id);
    }
}
