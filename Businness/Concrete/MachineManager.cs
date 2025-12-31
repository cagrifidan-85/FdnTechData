using Business.Abstract;
using Business.Constants;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class MachineManager : IMachineServices
    {
        
        private IMachineDAL _machinesDAL;
        // Constructor Injection  => Bağımlılığı (IAlarm Dal) dışardan enjekte etmemiz beklenecek
        public MachineManager(IMachineDAL machinesDAL)=>  _machinesDAL = machinesDAL;
          
        

        public async Task<IDataResult<List<Machine>>> GetList(PaginationFilter paginationFilter)
        {
            var result = await _machinesDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
                .Take(paginationFilter.PageSize).ToList();


            if (result.Count != 0)
                return new SuccessDataResult<List<Machine>>(result, result.Count, "Machine List Bringed Successfully");
            else
                return new ErrorDataResult<List<Machine>>(result, "Machine List is Null");

        }

        public async Task<IDataResult<List<Machine>>> GetList()
        {
            var result = await _machinesDAL.GetList();

            if (result.Count != 0)
                return new SuccessDataResult<List<Machine>>(result, result.Count, "Machine List Bringed Successfully");
            else
                return new ErrorDataResult<List<Machine>>(result, "Machine List is Null");

        }

        public async Task<IDataResult<Machine>> GetBySerialNumber(string SerialNo)
        {
            var result=  await _machinesDAL.Get(a => a.SerialNumber == SerialNo);

            if(result!=null)
                return new SuccessDataResult<Machine>(result,  "Machine List Bringed Successfully");
            else
                return new ErrorDataResult<Machine>(result, "Machine Not Found");
        }

        public async Task<Machine> Add(object machine)
        {
            dynamic o = JObject.Parse(machine.ToString());
            var mak = new Machine();

            mak.Family = o.Family;
            mak.SerialNumber = o.SerialNumber;
            mak.Model = o.Model;
            mak.ActivationCode = o.ActivationCode;
            mak.MachineUniqueId = o.MachineUniqueId;



            // var result = null;

            // if ( bulut.Any(a=> a.ActivationCode== "ActivationCode" && a.serialNumber== "serialNumber"))
            // bulut
            //      result = await _machinesDAL.Add(mak);
            //return new SuccessDataResult<Machine>(result, "Machine Add Successfully");
            //else
            // return new ErrorDataResult<Machine>(result, "Machine Not Found in Cloud Data");


            await _machinesDAL.Add(mak);
            return mak;
        }

        public async Task<Machine> Update(Machine machine)
        {
            await _machinesDAL.Update(machine);
            return machine;
        }
    }
}
