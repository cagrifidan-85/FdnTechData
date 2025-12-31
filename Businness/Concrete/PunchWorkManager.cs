using Business.Abstract;
using Core.Entities;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class PunchWorkManager : IPunchServices
    {
        private ITransactionPunchDAL _PunchDAL;

        // Constructor Injection  => Bağımlılığı (ITransactionPunchDAL Dal) dışardan enjekte etmemiz beklenecek
        public PunchWorkManager(ITransactionPunchDAL punchDAL) => _PunchDAL = punchDAL;

        public async Task<IDataResult<PunchWork>> GetByID(int ID)
        {
            var result = await _PunchDAL.Get(x => x.Id == ID);

            if (result != null)
                return new SuccessDataResult<PunchWork>(result, "Selected Punch Transactions Bringed Successfully");
            else
                return new ErrorDataResult<PunchWork>(result, " Punch Transaction Not Found");
        }

        public async Task<IDataResult<List<PunchWork>>> GetPagedList(PaginationFilter paginationFilter)
        {
            var result = await _PunchDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<PunchWork>>(result, result.Count, " Punch Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PunchWork>>(result, " Punch Transactions List is Null");
        }
        public async Task<IDataResult<List<PunchWork>>> GetFilteredList(string afterThisDateTime)
        {
            var result = await _PunchDAL.GetList();

            if (afterThisDateTime != null)
            {
                string timeString = afterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = result.Where(a => a.ProgramStart >= dateVal).ToList();
            }

            if (result.Count != 0)
                return new SuccessDataResult<List<PunchWork>>(result, result.Count, " Punch Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PunchWork>>(result, " Punch Transactions List is Null");
        }
        public async Task<IDataResult<PunchWork>> Add(PunchWork PunchWork)
        {
            await _PunchDAL.Add(PunchWork);

            return new SuccessDataResult<PunchWork>(PunchWork, "Punch Transaction Add or Update Successfully");
        }

        public async Task<IDataResult<PunchWork>> Update(PunchWork PunchWork)
        {
            await _PunchDAL.Update(PunchWork);
            return new SuccessDataResult<PunchWork>(PunchWork, "Punch Transaction Update Successfully");
        }

        public async Task<PunchWork> IsExist(int Mid, int Lid)
        {
            return await _PunchDAL.Get(x => x.MachineId == Mid && x.Lid == Lid);
        }
    }
}
