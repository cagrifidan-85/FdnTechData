using Business.Abstract;
using Core.Aspect.AutoFac.Caching;
using Core.CrossCuttingConserns.Logging;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using Entities.Concrete;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class LaserLiveDataManager : ILaserLiveDataServices
    {
        private ILaserLiveDataDAL _liveDataDAL;

        // Constructor Based  Dependency Injection  => Bağımlılığı (ILiveData Dal) dışardan enjekte etmemiz beklenecek
        // Amaç şu an kullandığımız EF tabanlı db ORM e bağımlı kalmadan olası değişikliklere cevap verebilme ( örneğin NHibernate geçiş söz konusu olabilir )
        public LaserLiveDataManager(ILaserLiveDataDAL liveDataDAL) => _liveDataDAL = liveDataDAL;



        public async Task<IDataResult<List<LaserLiveData>>> GetList(PaginationFilter paginationFilter)
        {

            var result = await _liveDataDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
            .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<LaserLiveData>>(result, result.Count, " Alarm List Bringed Successfully ");
            else
                return new ErrorDataResult<List<LaserLiveData>>(result, " Alarm List is Null");

        }



        public async Task<IResult> Add(object liveData)
        {
            JObject o = JObject.Parse(liveData.ToString());

            dynamic machine = o["makine"];
            dynamic item = o["livedata"];

            var ld = new LaserLiveData();

            ld.MachineId = machine.mid;

            ld.HmiVersion = item.HmiVersion;
            ld.DataAgentVersion = item.DataAgentVersion;
            ld.AgentVersion = item.versiyon;
            ld.Alarm = item.Alarm;
            ld.ProgramName = item.ProgramName;
            ld.ActiveUserName = item.ActiveUserName;
            ld.ChannelStatus = item.ChannelStatus;
            ld.MachineStatus = item.MachineStatus;
            ld.AutoCycle = item.AutoCycle;
            ld.TotalPart = item.TotalPart;
            ld.TotalContour = item.TotalContour;
            ld.Power = item.Power;
            ld.Speed = item.Speed;
            ld.Tasklist = item.Tasklist;
            ld.AgentVersion = item.versiyon;
            ld.Percentage = item.Percentage;
            ld.ProgramGuid = item.ProgramGuid;
            ld.GroupGuid = item.GroupGuid;

            await _liveDataDAL.Add(ld);

            return new SuccessResult("LiveData Add Successfully");
        }

        public async Task<LaserLiveData> Update(Object liveData)
        {
            JObject o = JObject.Parse(liveData.ToString());

            dynamic machine = o["makine"];
            dynamic item = o["livedata"];

            int machineId = machine.mid;

            var ld = _liveDataDAL.Get(x => x.MachineId == machineId).Result;

            ld.MachineId = machine.mid;
            ld.HmiVersion = item.HmiVersion;
            ld.DataAgentVersion = item.DataAgentVersion;
            ld.AgentVersion = item.versiyon;
            ld.Alarm = item.Alarm;
            ld.ProgramName = item.ProgramName;
            ld.ActiveUserName = item.ActiveUserName;
            ld.ChannelStatus = item.ChannelStatus;
            ld.MachineStatus = item.MachineStatus;
            ld.AutoCycle = item.AutoCycle;
            ld.TotalPart = item.TotalPart;
            ld.TotalContour = item.TotalContour;
            ld.Power = item.Power;
            ld.Speed = item.Speed;
            ld.Tasklist = item.Tasklist;
            ld.Percentage = item.Percentage;
            ld.ProgramGuid = item.ProgramGuid;
            ld.GroupGuid = item.GroupGuid;

            await _liveDataDAL.Update(ld);
            return ld;
        }

        public async Task<LaserLiveData> IsExist(int mid) => await _liveDataDAL.Get(x => x.MachineId == mid);

    }
}
