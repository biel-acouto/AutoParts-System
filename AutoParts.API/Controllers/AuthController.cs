using AutoParts.Application.Services;
using AutoParts.Domain.Entities;
using AutoParts.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;

    public AuthController(AppDbContext context, AuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    // Rota para cadastrar o primeiro usuário
    [HttpPost("register")]
    public async Task<IActionResult> Register(Usuario usuario)
    {
        // Em um projeto real, aqui você usaria BCrypt para criptografar a senha!
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Usuário criado com sucesso!" });
    }

    // Rota para fazer login e pegar o Token
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest login)
    {
        var user = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == login.Email && u.SenhaHash == login.Senha);

        if (user == null) return Unauthorized(new { message = "Email ou senha inválidos" });

        var token = _authService.GenerateToken(user);
        return Ok(new { token });
    }
}

public class LoginRequest 
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}