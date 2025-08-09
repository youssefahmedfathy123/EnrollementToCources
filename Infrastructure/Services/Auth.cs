using Application.Auth.Command;
using Application.Auth.Query;
using Application.Common.Interfaces;
using Domain.Entities;
using Gatherly.Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services
{
    public sealed class Auth : IAuth
    {

        private readonly UserManager<User> _userManager;
        private readonly IJwt _jwt;


        public Auth(UserManager<User> userManager, IJwt jwt)
        {
            _userManager = userManager;
            _jwt = jwt;
        }

        public async Task<Result<string>> HrSystem(RegisterByHrCommand input)
        {
            var findA = await _userManager.FindByEmailAsync(input.Email);
            var findB = await _userManager.FindByNameAsync(input.userName);
            
            if (findA is not null || findB is not null)
                return Result.Failure<string>(new Error("userIsFound","Email or Username is already existed,Try again!"));

            var user = new User
            {
                Email = input.Email,
                UserName = input.userName,
                FullName = input.Name,
                EmailConfirmed = true,
            };
            var create = await _userManager.CreateAsync(user, input.password);

            if (!create.Succeeded)
            {
                var errors = string.Join(", ", create.Errors.Select(e => e.Description));
                return Result.Failure<string>(new Error("CreationError", errors));
            }


            var addToRole =  await _userManager.AddToRoleAsync(user, input.role.ToString());

            if (!addToRole.Succeeded)
            {
                var errors = string.Join(", ", addToRole.Errors.Select(e => e.Description));
                return Result.Failure<string>(new Error("CreationError", errors));
            }
            var roles = await _userManager.GetRolesAsync(user);

            return Result.Success(await _jwt.GenerateToken(roles.ToList(),user.UserName,user.Id));

        }


        public async Task<Result<string>> Login(LoginQuery login)
        {
            var findA = await _userManager.FindByEmailAsync(login.Email);
            if (findA is null)
                return Result.Failure<string>(new Error("LoginError","Username or password is false!"));

           var pass = await _userManager.CheckPasswordAsync(findA, login.Password);
            if(!pass)
                return Result.Failure<string>(new Error("LoginError", "Username or password is false!"));

            var roles = await _userManager.GetRolesAsync(findA);

            return Result.Success(await _jwt.GenerateToken(roles.ToList(), findA.UserName, findA.Id));

        }



    }
}


