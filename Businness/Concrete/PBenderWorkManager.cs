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
    public class PBenderWorkManager : IPBenderServices
    {
        private ITransactionPBenderDAL _PBenderDAL;
        // Constructor Injection  => Bağımlılığı (ITransactionPBenderDAL Dal) dışardan enjekte etmemiz beklenecek
        public PBenderWorkManager (ITransactionPBenderDAL pBenderDAL)
        {
            _PBenderDAL = pBenderDAL;
        }
   

        public async Task<IDataResult< List<PBenderWork>> > GetPagedList(PaginationFilter paginationFilter)
        {
            var result = await _PBenderDAL.GetList();
            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<PBenderWork>>(result, result.Count," PBender Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PBenderWork>>(result, " PBender Transactions List is Null");
        }
        public async Task< IDataResult<List<PBenderWork>>> GetFilteredList(string afterThisDateTime)
        {
            var result =await  _PBenderDAL.GetList();

            if (afterThisDateTime != null)
            {
                string timeString = afterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = result.Where(a => a.ProgramStart >= dateVal).ToList();
            }

            if (result.Count != 0)
                return new SuccessDataResult<List<PBenderWork>>(result,result.Count, " PBender Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<PBenderWork>>(result, " PBender Transactions List is Null");
        }

        public async Task< IDataResult<PBenderWork>> Add(PBenderWork PBenderWork)
        {        
                await _PBenderDAL.Add(PBenderWork);
         
            return new SuccessDataResult<PBenderWork>(PBenderWork, "PBender Transaction Add Successfully");
        }

        public async Task<PBenderWork> IsExist(int Mid, int Lid)
        {
            return await _PBenderDAL.Get(x => x.MachineId == Mid && x.Lid == Lid);
        }
         

        public async Task<IDataResult<PBenderWork>> Update(PBenderWork PBenderWork)
        {
            await _PBenderDAL.Update(PBenderWork);

            return new SuccessDataResult<PBenderWork>(PBenderWork, "PBender Transaction Update Successfully");
        }
    }
}
