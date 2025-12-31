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
    public class PressBrakeWorkManager : IPressBrakeServices
    {
        private ITransactionPressBrakeDAL _PressBrakesDAL;

        // Constructor Injection  => Bağımlılığı (PressBrakeDAL) dışardan enjekte etmemiz beklenecek
        public PressBrakeWorkManager(ITransactionPressBrakeDAL pressBrakeDAL)=> _PressBrakesDAL = pressBrakeDAL;   


        public async Task<IDataResult<List<PressBrakeWork>>> GetPagedList(PaginationFilter paginationFilter)
        {
            var result = await _PressBrakesDAL.GetList();
            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<PressBrakeWork>>(result, result.Count, " PressBrake Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PressBrakeWork>>(result, " PressBrake Transactions List is Null");
        }

        public async Task<IDataResult<List<PressBrakeWork>>> GetFilteredList(string afterThisDateTime)
        {
            var result = await _PressBrakesDAL.GetList();

            if (afterThisDateTime != null)
            {
                string timeString = afterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = result.Where(a => a.ProgramStart >= dateVal).ToList();
            }

            result = result.OrderBy(a => a.Id).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<PressBrakeWork>>(result, result.Count, " PressBrake Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PressBrakeWork>>(result, " PressBrake Transactions List is Null");
        }

        public async Task<IDataResult<PressBrakeWork>> Add(PressBrakeWork PressBrakeWork)
        {
            await _PressBrakesDAL.Add(PressBrakeWork);

            return new SuccessDataResult<PressBrakeWork>(PressBrakeWork, "PressBrakeWork Add Successfully");
        }

        public async Task<PressBrakeWork> IsExist(int Mid, int Lid)
        {
            return await _PressBrakesDAL.Get(x => x.MachineId == Mid && x.Lid == Lid);
        }

        public async Task<IDataResult<PressBrakeWork>> Update(PressBrakeWork PressBrakeWork)
        {
            await _PressBrakesDAL.Update(PressBrakeWork);
            return new SuccessDataResult<PressBrakeWork>(PressBrakeWork, "PressBrakeWork Update Successfully");
        }
    }
}
