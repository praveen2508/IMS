using IMS.Application.DTO.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Application.Contracts
{
    public interface IUserService
    {
        Task<bool> SignUpAsync(SignupRequest req);
    }
}
