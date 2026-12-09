using System.Security.Claims;
using aula11.Dados;
using aula11b.DTO;
using aula11b.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace aula11b.Controllers;

public class LoginController(AdocaoDBContext context) : Controller
{
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    [AllowAnonymous]
    public IActionResult Index() => View();

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastroUsuarioDTO cadastro)
    {
        if (!ModelState.IsValid)
        {
            TempData["Erro"] = "Confira os dados informados e tente novamente.";
            return RedirectToAction("Cadastro", "Home");
        }

        if (await context.Usuario.AnyAsync(usuario => usuario.email == cadastro.Email))
        {
            TempData["Erro"] = "Já existe um cadastro com esse email.";
            return RedirectToAction("Cadastro", "Home");
        }

        var usuario = new Usuario
        {
            localizacao_usua = cadastro.Localizacao,
            email = cadastro.Email,
            idade_usua = cadastro.Idade,
            nome_usua = cadastro.Nome,
            telefone_usua = cadastro.Telefone,
            cpf = cadastro.Cpf
        };
        usuario.senha = _passwordHasher.HashPassword(usuario, cadastro.Senha);

        context.Usuario.Add(usuario);
        await context.SaveChangesAsync();

        TempData["Sucesso"] = "Cadastro realizado. Agora você pode entrar.";
        return RedirectToAction("Cadastro", "Home");
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Autenticar(LoginDTO login)
    {
        if (!ModelState.IsValid)
        {
            TempData["Erro"] = "Informe um email e uma senha válidos.";
            return RedirectToAction(nameof(Index));
        }

        var usuario = await context.Usuario
            .SingleOrDefaultAsync(item => item.email == login.Email);

        if (usuario?.senha is null ||
            _passwordHasher.VerifyHashedPassword(usuario, usuario.senha, login.Senha) == PasswordVerificationResult.Failed)
        {
            TempData["Erro"] = "Email ou senha incorretos.";
            return RedirectToAction(nameof(Index));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.id_usuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.nome_usua),
            new Claim(ClaimTypes.Email, usuario.email)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        TempData["Sucesso"] = $"Login realizado. Bem-vindo, {usuario.nome_usua}.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }
}
