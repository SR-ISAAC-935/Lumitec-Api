

using LumitecAPI.Clases;
using LumitecAPI.Custom;
using LumitecAPI.Data;
using LumitecAPI.Models;
using LumitecAPI.Models.DTOS;
using LumitecAPI.Services.AuthServices.AuthInterface;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LumitecAPI.Services.AuthServices
{
    public class AuthServices : ISesionService
    {
        private readonly ILogger<AuthServices> _logger;
        private readonly LumitecContext _context;
        private readonly Utilities _utilities;
        public AuthServices(ILogger<AuthServices> logger, LumitecContext context, Utilities utilities)
        {
            _logger = logger;
            _context = context;
            _utilities = utilities;
        }
        public async Task<ClsServiceResult<TokensDTO>> Login(string username, string password)
        {
            try
            {
                if (username == null || password == null)
                {
                    return ClsServiceResult<TokensDTO>.Fail("el usuario o la contraseña no pueden ser vacios");
                }
                var user = await _context.Usuarios.FirstOrDefaultAsync(a => a.Users == username && a.Passwords== _utilities.encriptarSHA256(password));
                if (user == null)
                {
                    return ClsServiceResult<TokensDTO>.Fail("Usuario y contraseña incorrectos");
                }
                if (user.idRoleNavigation == null)
                {
                    return ClsServiceResult<TokensDTO>.Fail("no hay navegacion en este momento");
                }
                var token = _utilities.generarJwT(user, user.idRoleNavigation);
                var refeshToken = _utilities.GenerateRefreshToken();
                user.RefreshToken = refeshToken;
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
                await _context.SaveChangesAsync();
                return ClsServiceResult<TokensDTO>.Ok("login exitoso", new TokensDTO {
                Token=token,
                RefreshToken=refeshToken
                });

            }
            catch (Exception e)
            {
                _logger.LogError(e, "error al iniciar sesion");
                return ClsServiceResult<TokensDTO>.Fail("no se pudo iniciar sesion llama soporte");
            }
        }

        public async Task<ClsServiceResult<TokensDTO>> RefreshToken(string token, string refreshtoken)
        {
            try
            {
                if (token == null || refreshtoken == null)
                {
                    return ClsServiceResult<TokensDTO>.Fail("token o refreshtoken no pueden ser vacios");
                }
                var user = await _context.Usuarios.FirstOrDefaultAsync(a => a.RefreshToken == refreshtoken);
                if (user == null || user.idRoleNavigation == null)
                {
                    return ClsServiceResult<TokensDTO>.Fail("refreshtoken no valido");
                }
                if (user.RefreshTokenExpiryTime <= DateTime.Now)
                {
                    return ClsServiceResult<TokensDTO>.Fail("refreshtoken expirado");
                }
                var newAccessToken = _utilities.generarJwT(user, user.idRoleNavigation);
                var newRefreshToken = _utilities.GenerateRefreshToken();

                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
                await _context.SaveChangesAsync();
                return ClsServiceResult<TokensDTO>.Ok("token actualizado", new TokensDTO
                {
                    Token = newAccessToken,
                    RefreshToken = newRefreshToken
                });
            }
            catch(Exception e)
            {
                _logger.LogError(e, "ocurrio un error, contacta con soporte");
                return ClsServiceResult<TokensDTO>.Fail("no se pudo actualizar el token, contacta con soporte");
            }
        }

       public async Task<ClsServiceResult<string>> Register(string username, string password)
        {
            try
            {
                if (username == null || password == null)
                {
                    return ClsServiceResult<string>.Fail("el usuario o la contraseña no pueden ser vacios");
                }

                var user = await _context.Usuarios.FirstOrDefaultAsync(a => a.Users == username);
                if (user != null)
                {
                    return ClsServiceResult<string>.Fail("elige un  nombre de usuario distinto");
                }

                string hashedPassword = _utilities.encriptarSHA256(password);

                var newUser = new Usuario
                {
                    Users = username,
                    Passwords = hashedPassword
                };
                await _context.Usuarios.AddAsync(newUser);
                var result = await _context.SaveChangesAsync();
                if (result == 0)
                {
                    return ClsServiceResult<string>.Fail("no se pudo crear el usuario");
                }
                return ClsServiceResult<string>.Ok("usuario creado con exito", newUser.Users);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "error al crear al usuario atencion");
                return ClsServiceResult<string>.Fail("no se pudo crear el usuario contacte a soporte");
            }     
        }
       public async  Task<ClsServiceResult<bool>> Logout(ClaimsPrincipal User)
        {
            if (User.Claims == null)
            {
                return ClsServiceResult<bool>.Fail("imposible de cerrar sesion");
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (userId == null)
            {
                return ClsServiceResult<bool>.Fail("imposible de cerrar sesion");
            }
            if (int.TryParse(userId, out int id))
            {
                var tokenUser = await _context.Usuarios.FirstOrDefaultAsync(a => id ==a.idUser);
                if (tokenUser == null)
                {
                    return ClsServiceResult<bool>.Fail("usuario sin sesion");
                }
                tokenUser.RefreshTokenExpiryTime = DateTime.Now;
                tokenUser.RefreshToken = null;
                await _context.SaveChangesAsync();
                return ClsServiceResult<bool>.Ok("sesion cerrada con exito", true);
            }
            return ClsServiceResult<bool>.Fail("no se pudo cerrar sesion");
        }
    }
}
