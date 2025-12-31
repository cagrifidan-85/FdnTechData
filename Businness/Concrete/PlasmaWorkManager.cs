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
    public class PlasmaWorkManager : IPlasmaServices
    {
        private ITransactionPlasmaDAL _PlasmaDAL;
        // Constructor Injection  => Bağımlılığı (ITransactionPlasmaDAL) dışardan enjekte etmemiz beklenecek
        public PlasmaWorkManager(ITransactionPlasmaDAL plasmaDAL)
        {
            _PlasmaDAL = plasmaDAL;
        }
            

        public async Task<IDataResult<List<PlasmaWork>>> GetPagedList(PaginationFilter paginationFilter)
        {
            var result = await _PlasmaDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<PlasmaWork>>(result, result.Count, " Plasma Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PlasmaWork>>(result, " Plasma Transactions List is Null");
        }

        public async Task<IDataResult<List<PlasmaWork>>> GetFilteredList(string afterThisDateTime)
        {
            var result = await _PlasmaDAL.GetList();

            if (afterThisDateTime != null)
            {
                string timeString = afterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = result.Where(a => a.ProgramStart >= dateVal).ToList();
            }

            if (result.Count != 0)
                return new SuccessDataResult<List<PlasmaWork>>(result, result.Count, " Plasma Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PlasmaWork>>(result, " Plasma Transactions List is Null");
        }
        public async Task<IDataResult<PlasmaWork>> Add(PlasmaWork PlasmaWork)
        {
            await _PlasmaDAL.Add(PlasmaWork);

            return new SuccessDataResult<PlasmaWork>(PlasmaWork, "Plasma Transaction Add Successfully");
        }

        public async Task<PlasmaWork> IsExist(int Mid, int Lid)
        {
            return await _PlasmaDAL.Get(x => x.MachineId == Mid && x.Lid == Lid);
        }

        public async Task<IDataResult<PlasmaWork>> Update(PlasmaWork PlasmaWork)
        {
            await _PlasmaDAL.Update(PlasmaWork);

            return new SuccessDataResult<PlasmaWork>(PlasmaWork, "Plasma Transaction Update Successfully");
        }
    }
}
