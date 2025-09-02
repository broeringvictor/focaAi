using FocaAi.Domain.IdentityContext.Entities;
using Microsoft.AspNetCore.Identity;

namespace FocaAi.Application.IdentityContext.Password.Forgot.VerifyByEmail.Contracts;

public interface IRepository : FocaAi.Domain.SharedContext.Repository.Abstractions.IRepository<ExtendIdentityUser>
{ 
    Task<ExtendIdentityUser?> FindByEmailAsync(string email);
    Task<IdentityResult> ResetPasswordAsync(ExtendIdentityUser user, string token, string newPassword);
}