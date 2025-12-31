using Business.Abstract;
using Business.Constants;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class MachineStateManager : IMachineStateServices
    {
        private IMachineStateDAL _machineStateDAL;
        private IStateDAL _StateDAL;
        // Constructor Injection  => Bağımlılığı (IAlarm Dal) dışardan enjekte etmemiz beklenecek
        public MachineStateManager(IMachineStateDAL machinesStateDAL, IStateDAL stateDAL)
        {
            _machineStateDAL = machinesStateDAL;
            _StateDAL = stateDAL;
        }

        public async Task<IDataResult<List<MachineState>>> GetList(PaginationFilter paginationFilter)
        {
            var result = await _machineStateDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList(); ;

            if (result.Count != 0)
                return new SuccessDataResult<List<MachineState>>(result, result.Count, "Machine State List Bringed Successfully");
            else
                return new ErrorDataResult<List<MachineState>>(result, "Machine State List is Null");
        }

        public async Task<IDataResult<List<MachineState>>> GetList()
        {
            var result = await _machineStateDAL.GetList();

            if (result.Count != 0)
                return new SuccessDataResult<List<MachineState>>(result, result.Count, "Machine State List Bringed Successfully");
            else
                return new ErrorDataResult<List<MachineState>>(result, "Machine State List is Null");
        }

        public async Task<IDataResult<List<MachineState>>> GetByID(int? ID)
        {
           
            var result = ID != null ? await _machineStateDAL.GetList(a => a.MachineId > ID) : await _machineStateDAL.GetList();

            if(result.Count != 0)
                return new SuccessDataResult<List<MachineState>>(result, result.Count, "Selected Machine State Bringed Successfully");
            else
                return new ErrorDataResult<List<MachineState>>(result, "Machine State Not Found");
        }

        public async Task<IDataResult<MachineState>> Add(MachineState machineState)
        {
            await _machineStateDAL.Add(machineState);

            return new SuccessDataResult<MachineState>(machineState, "Machine Add Successfully");
        }

        public async Task<IDataResult<MachineState>> Update(MachineState machineState)
        {
            await _machineStateDAL.Update(machineState);

            return new SuccessDataResult<MachineState>(machineState, "Machine Update Successfully");
        }

        public async Task<MachineState> IsExist(int mid, int Lid)
        {
            return await _machineStateDAL.Get(x => x.MachineId == mid && x.Lid == Lid);
        }

    }
}
