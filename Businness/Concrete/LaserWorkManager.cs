using Business.Abstract;
using Core.Aspect.AutoFac.Caching;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class LaserWorkManager : ILaserServices
    {
        private ITransactionLaserDAL _LaserDAL;

        // Constructor Injection  => Bağımlılığı (ITransactionLaserDAL) dışardan enjekte etmemiz beklenecek
        public LaserWorkManager(ITransactionLaserDAL laserDAL)
        {
            _LaserDAL = laserDAL;
        }


        public async Task<IDataResult<LaserWork>> GetByID(int ID)
        {
            var result = await _LaserDAL.Get(x => x.Id == ID);

            if (result != null)
                return new SuccessDataResult<LaserWork>(result, "Selected Laser Transactions Bringed Successfully");
            else
                return new ErrorDataResult<LaserWork>(result, " Laser Transaction Not Found");
        }

        public async Task<IDataResult<List<LaserWork>>> GetPagedList(PaginationFilter paginationFilter)
        {
            var result = await _LaserDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<LaserWork>>(result, result.Count, " Laser Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<LaserWork>>(result, " Laser Transactions List is Null");
        }

        public async Task<IDataResult<List<LaserWork>>> GetList()
        {
            var result = await _LaserDAL.GetList();

            if (result.Count != 0)
                return new SuccessDataResult<List<LaserWork>>(result, result.Count, " Laser Transactions List Bringed Successfully ");
            else
                return new ErrorDataResult<List<LaserWork>>(result, " Laser Transactions List is Null");
        }


        public async Task<IDataResult<LaserWork>> Add(LaserWork LaserWork)
        {
            await _LaserDAL.Add(LaserWork);

            return new SuccessDataResult<LaserWork>(LaserWork, "LaserWork Add Successfully");
        }

        public async Task<IDataResult<LaserWork>> Update(LaserWork LaserWork)
        {
            await _LaserDAL.Update(LaserWork);
            return new SuccessDataResult<LaserWork>(LaserWork, "LaserWork  Update Successfully");
        }


        public async Task<LaserWork> IsExist(int mid, int id)
        {
            return await _LaserDAL.Get(x => x.MachineId == mid && x.Lid == id);
        }

        public async Task<IDataResult<List<LaserWork>>> GetFilteredList(string AfterThisDateTime)
        {

            List<LaserWork> result = new List<LaserWork>();


            if (AfterThisDateTime != null)
            {
                string timeString = AfterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = await _LaserDAL.GetList(a => a.ProgramStart >= dateVal);

                result= result.OrderBy(a => a.Id).ToList();
            }



            if (result.Count != 0)
                return new SuccessDataResult<List<LaserWork>>(result, result.Count, "LaserWork List Bringed Successfully ");
            else
                return new ErrorDataResult<List<LaserWork>>(result, "LaserWork List is Null");

        }

       
    }
}
