using E_Commerce.Shared.ComminResult;
using E_Commerce.Shared.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServicesAbstraction
{
    public interface IAuthenticationServices
    {
        Task<Result<UserDto>> Register (RegisterDto registerDto);
        Task<Result<UserDto>> Login (LoginDto registerDto);
    }
}
