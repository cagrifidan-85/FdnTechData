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
    public interface IPBenderServices
    {
        Task<IDataResult<List<PBenderWork>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<PBenderWork>>> GetFilteredList(string afterThisDateTime);
        Task<IDataResult<PBenderWork>> Add(PBenderWork PBenderWork);
        Task<IDataResult<PBenderWork>> Update(PBenderWork PBenderWork);
        Task<PBenderWork> IsExist(int mid, int id);
    }
}
