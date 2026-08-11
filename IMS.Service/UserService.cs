using IMS.Application.Contracts;
using IMS.Application.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Application
{
    public class UserService : IUserService
    {
        public UserService() { }
        public Task<bool> SignUpAsync(SignupRequest req)
        {
            return Task.FromResult(true);
        }
    }
}
