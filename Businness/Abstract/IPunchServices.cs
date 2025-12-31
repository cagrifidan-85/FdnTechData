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
    public interface IPunchServices
    {
        Task<IDataResult<List<PunchWork>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<PunchWork>>> GetFilteredList(string afterThisDateTime);
        Task<IDataResult<PunchWork>> Add(PunchWork PunchWork);
        Task<IDataResult<PunchWork>> Update(PunchWork PunchWork);
        Task<PunchWork> IsExist(int mid, int id);
    }
}
