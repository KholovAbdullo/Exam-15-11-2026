
using Application.DTOs.Tokens;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<Users> user, SignInManager<Users> manager,TokenService tokenService) : ControllerBase
{
    private UserManager<Users> user1 = user;
    private SignInManager<Users> user2 = manager;
    private TokenService service = tokenService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username и Password обязательны" });

            var User = new Users {UserName = request.Username};
            var res = await user1.CreateAsync(User, request.Password);
        return res.Succeeded
               ? Ok("Ok")
               : BadRequest(res.Errors);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "Username и Password обязательны" });

        var res = await user2.PasswordSignInAsync(request.Username,request.Password,isPersistent: false, lockoutOnFailure: false);
        if (!res.Succeeded)
        {
            return Unauthorized();
        }

        var appUser = await user1.FindByNameAsync(request.Username);

        if (appUser == null)
        {
            return Unauthorized();
        }

        var token = service.CreateToken(appUser);

        return Ok(new AuthResponse{Token = token});
    }
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await user2.SignOutAsync();
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }
}
