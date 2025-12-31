using Core.Entities.Concrete;
using DAL.Abstract;
using Businnes.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class StateManager : IStateService
    {
        private IStateDAL _stateDal;
        // Constructor Injection => Bağımlılığı (IMachine Dal) dışardan enjekte etmemiz beklenecek
        public StateManager(IStateDAL stateDal)
        {
            _stateDal = stateDal;
        }
      

        public async Task<State> Get(int stateType)
        {
            return  await _stateDal.Get(u => u.StateType == stateType);
        }
    }
}
