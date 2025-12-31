
using Core.Entities.Concrete;
using Core.Utilities.Results.Abstract;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


namespace FdnTechConnect.Businnes.Abstract
{
    public interface IUserService
    {
        Task<User> Get(string email, string password);
        Task<List<User>> GetByRole(RoleType roleType);
        Task<Core.Utilities.Results.Abstract.IResult> Add(User user);
        Task<User> GetCurrentUser(IHttpContextAccessor httpContextAccessor);
    }
}
