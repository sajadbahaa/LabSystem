using AutoMapper;
using LAB_Buisness.Auth.Model;
using LAB_Buisness.DTOs;
using LAB_Buisness.DTOs.Auth;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LAB_Buisness.Services
{
    public class AuthService(UserManager<ApplicationUser> _userManager, IMapper _mapper
        , IOptions<JwtSetting> _JwtSetting, RoleManager<IdentityRole> _roleManager) : IAuthRepository
    {
        public async Task<OperationResult> AddRoleAsync(RoleModel mpdel)
        {
            var user = await _userManager.FindByIdAsync(mpdel.UserId);

            if (user == null || !await _roleManager.RoleExistsAsync(mpdel.RoleName))
            {
                return new OperationResult { Success = false, Message = "User Id or Role Not Found." };
            }

            if (await _userManager.IsInRoleAsync(user, mpdel.RoleName))
            {
                return new OperationResult { Success = false, Message = "User already has this role." };
            }

            var result = await _userManager.AddToRoleAsync(user, mpdel.RoleName);

            if (result.Succeeded)
            {
                return new OperationResult
                {
                    Success = true,
                    Message = "Role added successfully.",
                };
            }

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<OperationResult> ChangePasswordAsync(ChangePasswordModel model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return new OperationResult { Success = false, Message = "المستخدم غير موجود." };

            var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تم تغيير كلمة المرور بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<OperationResult> DeleteUserAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            if (user == null)
                return new OperationResult { Success = false, Message = "المستخدم غير موجود." };

            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تم حذف المستخدم بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var userDto = _mapper.Map<UserDto>(user);

                userDto.Roles = [.. roles];
                userDto.IsLocked = user.LockoutEnabled
                                   && user.LockoutEnd.HasValue
                                   && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

                userDtos.Add(userDto);
            }

            return userDtos;
        }

        public async Task<UserDto?> GetUserDetailsAsync(string username)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.UserName == username);

            if (user == null)
                return null;

            var userDto = _mapper.Map<UserDto>(user);
            userDto.Roles = [.. (await _userManager.GetRolesAsync(user))];
            return userDto;

        }

        public async Task<bool> IsUserExistsAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);
            return user != null;
        }

        public async Task<OperationResult> LockUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new OperationResult { Success = false, Message = "المستخدم غير موجود." };

            user.LockoutEnabled = true;

            user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(50);

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تم قفل المستخدم بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<AuthModel> LoginAsync(TokenRequestModel model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return new AuthModel { Message = "اسم المستخدم أو كلمة المرور غير صحيحة." };

            if (user.LockoutEnabled && user.LockoutEnd > DateTimeOffset.UtcNow)
                return new AuthModel { Message = "تم قفل الحساب مؤقتاً. يرجى المحاولة لاحقاً." };

            user.LastLoginDate = DateTime.UtcNow;

            RefreshToken? refreshToken = null;
            if (user.RefreshTokens != null && user.RefreshTokens.Any(t => t.IsActive))
            {
                refreshToken = user.RefreshTokens.First(t => t.IsActive);
                refreshToken.ExpiresOn = DateTime.UtcNow.AddDays(3);
            }
            else
            {
                refreshToken = GenerateRefreshToken();
                user.RefreshTokens ??= [];
                user.RefreshTokens.Add(refreshToken);
            }
            user.RefreshTokens.RemoveAll(t => !t.IsActive || t.ExpiresOn <= DateTime.UtcNow);

            await _userManager.UpdateAsync(user);

            var token = await CreateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            var authModel = _mapper.Map<AuthModel>(user);
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(token);
            authModel.Roles = [.. roles];
            authModel.RefreshToken = refreshToken.Token;
            authModel.RefreshTokenExpiresOn = refreshToken.ExpiresOn;

            return authModel;
        }

        public async Task<AuthModel> RefreshTokenAsync(string refreshToken)
        {
            var authModel = new AuthModel();

            var user = await _userManager.Users
                .SingleOrDefaultAsync(u => u.RefreshTokens != null && u.RefreshTokens.Any(t => t.Token == refreshToken));

            if (user == null)
            {
                authModel.Message = "التوكن غير صحيح.";
                return authModel;
            }

            var token = user.RefreshTokens?.SingleOrDefault(t => t.Token == refreshToken);

            if (token == null || !token.IsActive)
            {
                authModel.Message = "التوكن غير فعال .";
                return authModel;
            }

            token.RevokedOn = DateTime.UtcNow;

            user.RefreshTokens?.RemoveAll(t => !t.IsActive && t.Token != refreshToken);

            var newRefreshToken = GenerateRefreshToken();
            user.RefreshTokens ??= [];
            user.RefreshTokens.Add(newRefreshToken);

            await _userManager.UpdateAsync(user);

            var jwtToken = await CreateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            authModel = _mapper.Map<AuthModel>(user);
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtToken);
            authModel.Roles = [.. roles];
            authModel.RefreshToken = newRefreshToken.Token;
            authModel.RefreshTokenExpiresOn = newRefreshToken.ExpiresOn;
            authModel.IsAuthenticated = true;

            return authModel;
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

            var refreshToken = GenerateRefreshToken();
            user.RefreshTokens ??= [];
            user.RefreshTokens.Add(refreshToken);
            await _userManager.UpdateAsync(user);

            var token = await CreateToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            var authModel = _mapper.Map<AuthModel>(user);
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(token);
            authModel.Roles = [.. roles];
            authModel.RefreshToken = refreshToken.Token;
            authModel.RefreshTokenExpiresOn = refreshToken.ExpiresOn;

            return authModel;
        }

        public async Task<OperationResult> RemoveRoleAsync(RoleModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null || !await _roleManager.RoleExistsAsync(model.RoleName))
                return new OperationResult { Success = false, Message = "المستخدم او الدور غير موجود." };

            if (!await _userManager.IsInRoleAsync(user, model.RoleName))
                return new OperationResult { Success = false, Message = "المستخدم لا يحمل هذا الدور." };

            var result = await _userManager.RemoveFromRoleAsync(user, model.RoleName);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تمت إزالة الدور من المستخدم بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<OperationResult> ResetPasswordAsync(ResetPasswordModel model)
        {
            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
                return new OperationResult { Success = false, Message = "المستخدم غير موجود." };

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تمت إعادة تعيين كلمة المرور بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<OperationResult> UnlockUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new OperationResult { Success = false, Message = "المستخدم غير موجود." };

            user.LockoutEnd = null;
            user.LockoutEnabled = false;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return new OperationResult { Success = true, Message = "تم فك قفل المستخدم بنجاح." };

            return new OperationResult
            {
                Success = false,
                Message = string.Join(", ", result.Errors.Select(e => e.Description))
            };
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

        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return new RefreshToken
            {
                Token = WebEncoders.Base64UrlEncode(randomNumber),
                ExpiresOn = DateTime.UtcNow.AddHours(3),
                CreatesOn = DateTime.UtcNow
            };
        }
    }
}