using E_Commerce.Domain.IdintityModule;
using E_Commerce.ServicesAbstraction;
using E_Commerce.Shared.ComminResult;
using E_Commerce.Shared.IdentityDtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.DataProtection;

namespace E_Commerce.Services
{
    public class AuthenticationService (UserManager<AppUser> _userManager,IConfiguration _configuration) : IAuthenticationServices
    {
        public async Task<Result<UserDto>> Login(LoginDto registerDto)
        {
          var User = await _userManager.FindByEmailAsync(registerDto.Email);
            if (User is  null)
            {
               return Error.InvalidCredentials();
            }
            var CheackPassword = await _userManager.CheckPasswordAsync(User,registerDto.Password);
            if (!CheackPassword)
            {
                return Error.InvalidCredentials();
            }
            var token = await CreateToken(User);
            return new UserDto(User.Email!, User.Dispalyname,token);
        }

        public async Task<Result<UserDto>> Register(RegisterDto registerDto)
        {
           var user = new AppUser { Email = registerDto.Email,PhoneNumber=registerDto.Phone,Dispalyname=registerDto.Disbalyname,UserName=registerDto.UserName };
           var CheakOfCreating =await _userManager.CreateAsync(user,registerDto.Password);
            if (CheakOfCreating.Succeeded)
            {
                var token = await CreateToken(user);
                return new UserDto(user.Email, user.Dispalyname,token);
            }
            return CheakOfCreating.Errors.Select(e =>  Error.Validation(e.Code, e.Description)).ToList();
        }

        private async Task<string> CreateToken(AppUser user)
        {
            var claim = new List<Claim> ()
            {
                new Claim(JwtRegisteredClaimNames.Email,user.Email!),
                new Claim(JwtRegisteredClaimNames.Name,user.UserName!)
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                new Claim(ClaimTypes.Role, role);
            }

            string Secretkey = _configuration["JWTOptions:SecretKey"]=default!;
            var symmetric = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secretkey));
            var singed = new SigningCredentials(symmetric, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken
                (
                issuer: _configuration["JWTOptions:issuer"],
                expires: DateTime.UtcNow.AddHours(1),
                audience: _configuration ["JWTOptions:audience"],
                claims: claim,
                signingCredentials: singed
                ); 
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
