using Core.DataAccess.Abstract;
using Core.Entities.Concrete;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Abstract
{
   public interface  IStateDAL : IEnitityRepository<State>
    {
        //custom operations
    }
}
