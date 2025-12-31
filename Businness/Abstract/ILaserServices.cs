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
    public interface ILaserServices
    {
        Task<IDataResult<List<LaserWork>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<LaserWork>>> GetFilteredList(string afterThisDateTime);
        Task<IDataResult<LaserWork>> Add(LaserWork LaserWork);
        Task<IDataResult<LaserWork>> Update(LaserWork LaserWork);
        Task<LaserWork> IsExist(int mid, int id);
    }
}
