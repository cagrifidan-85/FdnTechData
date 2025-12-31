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
   public interface IAlarmServices
    {
        Task<IDataResult<List<Alarm>>> GetPagedList(PaginationFilter paginationFilter);
        Task<IDataResult<List<Alarm>>> GetFilteredList(int? MachineID, int? AlarmNumber, string? AfterThisDateTime);
        Task<IResult> Add(object alarm);
                     
    }
}
