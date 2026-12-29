using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgendaTreinos.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AgendaTreinos.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    public AuthController(IConfiguration config) => _config = config;

    /// <summary>Login de demonstração. Credenciais configuráveis por ambiente.</summary>
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var usuario = _config["DemoUser:Username"] ?? "demo";
        var senha = _config["DemoUser:Password"] ?? "demo123";
        if (request.Usuario != usuario || request.Senha != senha)
            return Unauthorized(new ErroResponse("Usuário ou senha inválidos."));

        var chave = _config["Jwt:Key"] ?? "chave-de-demonstracao-troque-em-producao-123456";
        var expiraEm = DateTime.UtcNow.AddHours(8);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "agenda-treinos-api",
            audience: _config["Jwt:Audience"] ?? "agenda-treinos-clientes",
            claims: new[] { new Claim(ClaimTypes.Name, usuario), new Claim(ClaimTypes.Role, "Personal") },
            expires: expiraEm,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)), SecurityAlgorithms.HmacSha256));

        return Ok(new LoginResponse(new JwtSecurityTokenHandler().WriteToken(token), expiraEm));
    }
}
