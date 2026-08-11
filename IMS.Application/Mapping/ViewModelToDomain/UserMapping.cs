using IMS.Application.DTO.Request;
using IMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Application.Mapping.ViewModelToDomain
{
    public class UserMapping
    {
        public User ConvertToDomain(SignupRequest signup)
        {
            return new User
            {
                CreatedAt = DateTime.Now,
                Email = signup.Email,
                FirstName = signup.FirstName,
                LastName = signup.LastName,
                IsEmailVerified = false,
                UserName = signup.UserName,
                //PasswordHash = BCrypt.Has(signup.Password),
                IsActive = true
            };
        }
    }
   
}
