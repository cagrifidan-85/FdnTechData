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
   public interface ILaserLiveDataServices
    {
        Task<IDataResult<List<LaserLiveData>>> GetList(PaginationFilter aginationFilter);
     
        Task<IResult> Add(object liveData);

        Task<LaserLiveData> Update(object liveData);

    }
}
