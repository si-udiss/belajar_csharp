using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using APICRUDSiswa.Models;
using APICRUDSiswa.Helpers;
using Newtonsoft.Json;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] Login dto)
    {
        DB.crud($"SELECT * FROM users WHERE username = '{dto.Username}'");
        int cek = DB.ds.Tables[0].Rows.Count;

        if(cek == 1)
        {
            var reader = DB.ds.Tables[0].Rows[0];

            string dbPass = reader["password"].ToString();

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, dbPass))
                return Unauthorized(new { message = "Password salah" });

            string token = GenerateJwtToken(dto.Username);

            return Ok(new { token, users = JsonConvert.SerializeObject(DB.ds.Tables[0]) });
        }

        return Unauthorized(new { message = "Username atau Password salah" });
    }

    private string GenerateJwtToken(string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, username)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: System.DateTime.Now.AddHours(3),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
