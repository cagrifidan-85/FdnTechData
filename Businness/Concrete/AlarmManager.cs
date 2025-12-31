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
    public class AlarmManager : IAlarmServices
    {
        private IAlarmDAL _alarmsDAL;
  
        // Constructor Based  Dependency Injection  => Bağımlılığı (IAlarm Dal) dışardan enjekte etmemiz beklenecek
        // Amaç şu an kullandığımız EF tabanlı db ORM e bağımlı kalmadan olası değişikliklere cevap verebilme ( örneğin NHibernate geçiş söz konusu olabilir )
        public AlarmManager(IAlarmDAL alarmsDAL ) => _alarmsDAL = alarmsDAL; 


        public async Task<IDataResult<List<Alarm>>> GetPagedList(PaginationFilter paginationFilter)
        {

            var result = await _alarmsDAL.GetList();

            result = result.OrderBy(a => a.Id).Skip((paginationFilter.PageNumber - 1) * (paginationFilter.PageSize))
            .Take(paginationFilter.PageSize).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<Alarm>>(result,result.Count, " Alarm List Bringed Successfully ");
            else
                return new ErrorDataResult<List<Alarm>>(result, " Alarm List is Null");

        }


        public async Task<IDataResult<List<Alarm>>> GetFilteredList(int? MachineID, int? AlarmNumber, string? AfterThisDateTime)
        {

            List<Alarm> result = new List<Alarm>();

            if (MachineID != 0 && AlarmNumber != 0)
                result = await _alarmsDAL.GetList(a => a.MachineId == Convert.ToInt32(MachineID) & a.Number == Convert.ToInt32(AlarmNumber));
            else if (MachineID == 0 && AlarmNumber == 0)
                result = await _alarmsDAL.GetList();
            else if (MachineID == 0)
                result = await _alarmsDAL.GetList(a => a.Number == Convert.ToInt32(AlarmNumber));
            else
                result = await _alarmsDAL.GetList(a => a.MachineId == Convert.ToInt32(MachineID));


            if (AfterThisDateTime != null)
            {
                string timeString = AfterThisDateTime.Replace("_", " ");

                DateTime dateVal = Convert.ToDateTime(timeString);

                result = result.Where(a => a.Occured >= dateVal).ToList();
            }

            result = result.OrderBy(a => a.Id).ToList();

            if (result.Count != 0)
                return new SuccessDataResult<List<Alarm>>(result, result.Count, "Alarm List Bringed Successfully ");
            else
                return new ErrorDataResult<List<Alarm>>(result, "Alarm List is Null");

        }
        public async Task<IResult> Add(object alarms)
        {
            JObject o = JObject.Parse(alarms.ToString());

            dynamic machine = o["makine"];

            foreach (dynamic item in o["siemensalarm"].ToList())
            {
                var alarm = new Alarm();

                alarm.MachineId = machine.mid;

                alarm.Lid = item.id;
                alarm.Occured = item.alarmtimestamp;
                alarm.Appeared = item.alarmbaslangic;
                alarm.Disappeared = item.alarmbitis;
                alarm.Number = item.alarmno;
                alarm.LocalLanguage = item.alarmyereldil;
                alarm.TextEnglish = item.alarmmetiningilizce;
                alarm.TextLocal = item.alarmmetinyerel;

                var result = IsExist(alarm.MachineId, alarm.Lid).Result;

                if (result == null)
                    await _alarmsDAL.Add(alarm);
                else
                {
                    alarm.Id = result.Id;
                    await _alarmsDAL.Update(alarm);
                }

            }
            return new SuccessResult( "Alarms Add or Update Successfully");
        }


        public async Task<Alarm> IsExist(int Mid, int Lid)
        {
            return await _alarmsDAL.Get(x => x.MachineId == Mid && x.Lid==Lid);
        }
    }
}
