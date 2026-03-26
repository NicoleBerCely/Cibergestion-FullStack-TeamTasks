using MediatR;
using NpsSystem.Domain.Interfaces;

namespace NpsSystem.Application.Features.Auth;

public record LoginCommand(string Username, string Password) : IRequest<string>;

public class LoginHandler : IRequestHandler<LoginCommand, string>
{
    private readonly IUserRepository _repo;
    private readonly IJwtProvider _jwt;

    public LoginHandler(IUserRepository repo, IJwtProvider jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    public async Task<string> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _repo.GetByUsernameAsync(request.Username);
        if (user == null) throw new Exception("Usuario no encontrado");
        if (user.IsBlocked) throw new Exception("Cuenta bloqueada por 3 intentos fallidos");

        if (user.Password != request.Password)
        {
            user.AccessFailedCount++;
            if (user.AccessFailedCount >= 3) user.IsBlocked = true;
            await _repo.UpdateAsync(user);
            throw new Exception($"Intento {user.AccessFailedCount}/3 fallido.");
        }

        user.AccessFailedCount = 0; // Resetear intentos si entra bien
        await _repo.UpdateAsync(user);
        return _jwt.GenerateToken(user); // Retorna el JWT de 5 min
    }
}