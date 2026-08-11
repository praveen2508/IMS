using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMS.Service.Contracts
{
    public interface IRoleService
    {
        Task AssignDefaultRole(Guid userId);
    }
}
