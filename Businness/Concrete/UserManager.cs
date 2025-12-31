using Businnes.Abstract;
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Core.Utilities.Results.Concrete;
using DAL.Abstract;
using FdnTechConnect.Businnes.Abstract;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FdnTechConnect.Business.Concrete
{
    public class UserManeger : IUserService
    {
        private IUserDAL _userDal;
        // Constructor Injection => Bağımlılığı (IMachine Dal) dışardan enjekte etmemiz beklenecek
        public UserManeger(IUserDAL userDal)
        {
            _userDal = userDal;
        }

        public async Task<Core.Utilities.Results.Abstract.IResult> Add(User user)
        {
            await _userDal.Add(user);

            return new Result(true, "Admin Yetkili Kullanıcı Eklendi");
        }

        public async Task<User> Get(string email, string password)
        {
            return await _userDal.Get(u => u.Email == email && u.Password == password);
        }

        public async Task<List<User>> GetByRole(RoleType roleType)
        {
            return await _userDal.GetList(x => x.RoleId == Convert.ToInt16(roleType));
        }

        public async Task<User> GetCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            var eMail = httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Email).Value;

            return await _userDal.Get(x => x.Email == eMail.ToString());
            
        }

      
    }
}
