using Business.Abstract;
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
    public class MachineRunningManager : IMachineRunningServices
    {
        private IMachineRunningDAL _machineRunningDAL;
        // Constructor Injection  => Bağımlılığı (IAlarm Dal) dışardan enjekte etmemiz beklenecek
        public MachineRunningManager(IMachineRunningDAL machineRunningDAL)
        {
            _machineRunningDAL = machineRunningDAL;
        }
            


        public async Task< IDataResult<List<MachineRunning>>> GetList(PaginationFilter paginationFilter)
        {
            var result = await _machineRunningDAL.GetList();
                
                result =result.OrderBy(a=> a.Id).OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();

            if (result.Count!=0)
                return new SuccessDataResult<List<MachineRunning>>(result, result.Count, "Selected Machine Running Bringed Successfully");
            else
                return new ErrorDataResult<List<MachineRunning>>(result,"Machine Running List is Null");
        }


        public async Task<IDataResult<List<MachineRunning>>> GetFilteredList(string AfterThisDateTime)
        {

            List<MachineRunning> result = new List<MachineRunning>();


            if (AfterThisDateTime != null)
            {
                string timeString = AfterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = await _machineRunningDAL.GetList(a => a.PowerOn >= dateVal);

                result = result.OrderBy(a => a.Id).ToList();               
            }

            if (result.Count != 0)
                return new SuccessDataResult<List<MachineRunning>>(result, result.Count, "Selected Machine Running Bringed Successfully");
            else
                return new ErrorDataResult<List<MachineRunning>>(result, "Machine Running List is Null");

        }


        public async Task< IDataResult<MachineRunning>> Add(MachineRunning machineRunning)
        {
            await _machineRunningDAL.Add(machineRunning);
            return new SuccessDataResult<MachineRunning>(machineRunning, "MachineRunning Add Successfully");
        }

        public async Task<IDataResult<MachineRunning>> Update(MachineRunning machineRunning)
        {
            await _machineRunningDAL.Update(machineRunning);
            return new SuccessDataResult<MachineRunning>(machineRunning, "MachineRunning Update Successfully");
        }

        public async Task<MachineRunning> IsExist(int mid, int id)
        {
            return await _machineRunningDAL.Get(x => x.MachineId == mid && x.Lid == id);
        }
    }
}
