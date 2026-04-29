using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared.IdentityDtos;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presentation.Controllers
{
    public class AuthController (IAuthenticationServices _authenticationServices) : BaseController
    {
        [HttpPost("Register")]
       public  async Task <ActionResult<UserDto>> Register ([FromBody]RegisterDto registerDto)
        {
           var result = await _authenticationServices.Register(registerDto);
           return HandlResult(result);
        }

        [HttpPost("Login")]
        public async Task <ActionResult<UserDto>> Login(LoginDto LoginDto)
        {
            var Result =await _authenticationServices.Login(LoginDto);
            return HandlResult(Result);
        }
    }
}
