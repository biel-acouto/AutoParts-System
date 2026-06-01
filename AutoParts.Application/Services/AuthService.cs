using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using AutoParts.Domain.Entities;

namespace AutoParts.Application.Services;

public class AuthService
{
    private readonly IConfiguration _config;

    // CORREÇÃO: O nome aqui deve ser exatamente igual ao da classe (AuthService)
    public AuthService(IConfiguration config) 
    {
        _config = config;
    }

    public string GenerateToken(Usuario usuario)
    {
        var keyString = _config["Jwt:Key"] ?? "ChaveSuperSecretaDePeloMenos32Caracteres";
        var key = Encoding.ASCII.GetBytes(keyString);
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Role),
                new Claim("id", usuario.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(3),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), 
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}