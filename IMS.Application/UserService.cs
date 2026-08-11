using IMS.Application.DTO.Request;
using IMS.Application.DTO.Response;
using IMS.Infrastructure;
using IMS.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Application
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _dbContext;
        public UserService(AppDbContext dbContext) { 
            _dbContext = dbContext;
        }

        Task<LoginResponse> IUserService.SignUpAsync(SignupRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
