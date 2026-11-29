using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentRegAPI.Models.DTOs;
using StudentRegAPI.Models.Entities;
using StudentRegAPI.Services.IServices;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentRegAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IConfiguration _configuration;
        private readonly IDbConnection _dbConnection;

        public UsersController(IConfiguration configuration, IDbService dbService)
        {
            _configuration = configuration;
            _dbConnection = dbService.ConnectDatabase();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            const string query = @"
                SELECT *
                FROM Users
                WHERE UserName = @UserName and Password = @Password; ";

            var user = await _dbConnection.QueryFirstOrDefaultAsync<User>(
                query,
                request);

            if (user == null)
            {
                return Ok(new
                {
                    Message = $"Invalid Username or Password"
                });
            }

            return Ok(new {
                jwt = GenerateJWTToken(user, ""),
                userName = user.UserName
            });
        }


        private string GenerateJWTToken(User user, string LogedUserRole)
        {

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, LogedUserRole),
            new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Key"])
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                  Int32.Parse(_configuration["JWT:AccessTokenExpiryMinutes"])
                ),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
