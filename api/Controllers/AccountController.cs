using System;
using api.Dtos.Account;
using api.Interface;
using api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace api.Controllers
{

    [Route("api/account")]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenizer;

        private readonly SignInManager<AppUser> _signManager;
        public AccountController(UserManager<AppUser> userManager, ITokenService tokenizer, SignInManager<AppUser> signManager)
        {
            _userManager = userManager;
            _tokenizer = tokenizer;
            _signManager = signManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var appUser = new AppUser
                {
                    UserName = registerDto.Username,
                    Email = registerDto.Email
                };

                var createdUser = await _userManager.CreateAsync(appUser, registerDto.Password);

                if (createdUser.Succeeded)
                {
                    var roleResoult = await _userManager.AddToRoleAsync(appUser, "User");

                    if (roleResoult.Succeeded)
                    {
                        var newUser = new RegisterSuccesDTO
                        {
                            UserName = appUser.UserName,
                            Email = appUser.Email,
                            Token = _tokenizer.createToken(appUser)
                        };
                        return Ok(newUser);
                    }

                    return StatusCode(500, roleResoult.Errors);
                }

                return StatusCode(500, createdUser.Errors);

            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userModel = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == loginInfo.UserName);

            if (userModel == null)
            {
                return Unauthorized("Invalid username!");
            }

            var result = await _signManager.CheckPasswordSignInAsync(userModel, loginInfo.Password, false);

            if (!result.Succeeded)
            {
                return Unauthorized("User not found and/or password inccorect");
            }

            return Ok(
                new RegisterSuccesDTO
                {
                    UserName = userModel.UserName,
                    Email = userModel.Email,
                    Token = _tokenizer.createToken(userModel)
                }
            );
        }
    }

}