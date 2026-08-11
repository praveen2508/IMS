using IMS.Application.DTO.Request;
using IMS.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Service.Contracts
{
    public interface IUserService
    {
        public Task<LoginResponse> SignUpAsync(SignupRequest request);
    }
}
