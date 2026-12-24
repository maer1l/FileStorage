using FileStorage.Data;
using FileStorage.DTO;
using FileStorage.Models;
using FileStorage.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FileStorage.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly FileStorageContext _context;
        private readonly UserManager<AspNetUser> _manager;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<AspNetRole> _roleManager;
        private readonly IToken _tokenService;

        public AuthController(FileStorageContext context, UserManager<AspNetUser> manager, 
            IConfiguration configuration, RoleManager<AspNetRole> roleManager, IWebHostEnvironment env, IToken tokenService)
        {
            _context = context;
            _manager = manager;
            _configuration = configuration;
            _roleManager = roleManager;
            _env = env;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto dto)
        {
            if (ModelState.IsValid)
            {
                string userid = "";
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    AspNetUser user = new AspNetUser();
                    user.Email = dto.email;
                    user.UserName = dto.username;
                    user.RegistrationDate = DateOnly.FromDateTime(DateTime.Today);
                    IdentityResult result = await _manager.CreateAsync(user, dto.password);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        return Conflict(result.Errors);
                    }

                    userid = user.Id;

                    Directory.CreateDirectory(@$"Storage\{user.Id}");

                    Storage storage = new Storage();
                    storage.UserId = user.Id;
                    storage.UsedCapacity = 5368709120;
                    storage.User = user;
                    _context.Storages.Add(storage);

                    await _context.SaveChangesAsync();

                    string guid = Guid.NewGuid().ToString();
                    if (await _tokenService.Exists(guid))
                        guid = await _tokenService.generateJTI();

                    var claims = new List<Claim> {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                        new Claim(JwtRegisteredClaimNames.Jti, guid),
                        new Claim(JwtRegisteredClaimNames.NameId, user.Id)
                    };

                    var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SigningKey"]));

                    int expiryInMinutes = 10080; // неделя 

                    var token = new JwtSecurityToken(
                      issuer: _configuration["Jwt:Site"],
                      audience: _configuration["Jwt:Site"],
                      claims: claims,
                      expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
                      signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
                    );
                    await transaction.CommitAsync();
                    return Ok(

                        new
                        {
                            access_token = new JwtSecurityTokenHandler().WriteToken(token),
                            userName = user.UserName,
                            expiration = token.ValidTo
                        }
                    );
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    if (Directory.Exists(@$"Storage\{userid}"))
                        Directory.Delete(@$"Storage\{userid}");
                    return StatusCode(500);
                }
            }
            return BadRequest();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _manager.FindByEmailAsync(dto.email);

            if (user != null && await _manager.CheckPasswordAsync(user, dto.password))
            {
                var guid = Guid.NewGuid().ToString();
                if (await _tokenService.Exists(guid))
                    guid = await _tokenService.generateJTI();

                // https://datatracker.ietf.org/doc/html/rfc7519#section-4
                var claims = new List<Claim> {
                    new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, guid),
                    new Claim(JwtRegisteredClaimNames.NameId, user.Id)
                };

                var roles = await _manager.GetRolesAsync(user);

                foreach (var role in roles)
                {
                    var roleClaim = new Claim(ClaimTypes.Role, role);
                    claims.Add(roleClaim);
                }

                var signingKey = new SymmetricSecurityKey(
                  Encoding.UTF8.GetBytes(_configuration["Jwt:SigningKey"]));

                int expiryInMinutes = 10080;

                var token = new JwtSecurityToken(
                  issuer: _configuration["Jwt:Site"],
                  audience: _configuration["Jwt:Site"],
                  claims: claims,
                  expires: DateTime.UtcNow.AddMinutes(expiryInMinutes),
                  signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
                );

                return Ok(
                  new
                  {
                      access_token = new JwtSecurityTokenHandler().WriteToken(token),
                      userName = user.UserName,
                      expiration = token.ValidTo
                  });
            }
            return Unauthorized();
        }

        [Authorize]
        [HttpPost("changeUsername")]
        public async Task<IActionResult> ChangeUsername([FromBody] string dto)
        {
            AspNetUser user = await _manager.GetUserAsync(User);
            var result = await _manager.SetUserNameAsync(user, dto);
            if(result.Succeeded)
                return Ok();

            return StatusCode(500);
        }

        [Authorize]
        [HttpPost("changePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            AspNetUser user = await _manager.GetUserAsync(User);
            var result = await _manager.ChangePasswordAsync(user, dto.oldPassword, dto.newPassword);
            if (result.Succeeded)
                return Ok();

            return StatusCode(500);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            IEnumerable<Claim> claims = User.Claims;
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                RevokedToken revokedToken = new RevokedToken();
                if (claims.Any(c => c.Type == "jti") && long.TryParse(claims.First(c => c.Type == "exp").Value, out long dt))
                {
                    string jti = claims.First(c => c.Type == "jti").Value;
                    DateTime expirationDate = DateTimeOffset.FromUnixTimeSeconds(dt).UtcDateTime;
                    if (!string.IsNullOrEmpty(jti) && expirationDate > DateTime.UtcNow)
                    {
                        revokedToken.Jti = jti;
                        revokedToken.TokenDeadDate = expirationDate;

                        _context.RevokedTokens.Add(revokedToken);
                        await _context.SaveChangesAsync();
                        await transaction.CommitAsync();
                        await _tokenService.AddToBlackList(claims);
                        return Ok();
                    }
                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500);
            }
            return StatusCode(500);
        }
    }
}
