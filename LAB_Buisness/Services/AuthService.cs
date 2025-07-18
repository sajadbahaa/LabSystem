using AutoMapper;
using LAB_Buisness.Auth;
using LAB_Buisness.Auth.Model;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LAB_Buisness.Services
{
    public class AuthService(UserManager<ApplicationUser> _userManager, IMapper _mapper
        , IOptions<JwtSetting> _JwtSetting) : IAuthRepository
    {
        public Task<bool> ChangePassword(string username, string oldPassword, string newPassword)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteUser(string username)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetUserDetails(string username)
        {
            throw new NotImplementedException();
        }

        public async Task<AuthModel> LoginAsync(TokenRequestModel model)
        {

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return new AuthModel { Message = "اسم المستخدم أو كلمة المرور غير صحيحة." };
            }
           
            //if (user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow)
            //{
            //    return new AuthModel { Message = "تم قفل الحساب مؤقتاً. يرجى المحاولة لاحقاً." };
            //}

            //_logger.LogInformation($"User {user.UserName} logged in successfully.");

            var token = await CreateToken(user);

            var roles = await _userManager.GetRolesAsync(user);

            return new AuthModel
            {
                IsAuthenticated = true,
                UserName = user.UserName!,
                Phones = user.PhoneNumber ?? string.Empty,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Roles = roles.ToList(),
                UserId = user.Id,
                ExpiresOn = token.ValidTo
            };
        }


        public async Task<AuthModel> RegisterAsync(RegisterModel model)
        {

            if (await _userManager.FindByNameAsync(model.UserName) != null)
                return new AuthModel { Message = "اسم المستخدم مستخدم بالفعل." };

            if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == model.PhoneNumber))
                return new AuthModel { Message = "رقم الهاتف مستخدم بالفعل." };

            var user = _mapper.Map<ApplicationUser>(model);

            var result = await _userManager.CreateAsync(user, model.PasswordHash);

            if (!result.Succeeded)
            {
                return new AuthModel { Message = string.Join(", ", result.Errors.Select(e => e.Description)) };
            }

            await _userManager.AddToRoleAsync(user, Roles.User);

            var token = await CreateToken(user);

            return new AuthModel
            {
                IsAuthenticated = true,
                UserName = user.UserName!,
                Phones = user.PhoneNumber!,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Roles = [.. (await _userManager.GetRolesAsync(user))],
                UserId = user.Id,
                ExpiresOn = token.ValidTo
            };
        }


        public Task<bool> ResetPassword(string username, string newPassword)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UserExists(string username)
        {
            throw new NotImplementedException();
        }

        private async Task<JwtSecurityToken> CreateToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            var roleClaims = roles.Select(role => new Claim(ClaimTypes.Role, role)).ToList();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserName ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("id", user.Id ?? string.Empty),
            };
            claims.AddRange(userClaims);
            claims.AddRange(roleClaims);

            var jwtSetting = _JwtSetting.Value;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSetting.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            return new JwtSecurityToken(
                issuer: jwtSetting.Issuer,
                audience: jwtSetting.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(jwtSetting.ExpirationDays),
                signingCredentials: creds
            );
        }
    }
}