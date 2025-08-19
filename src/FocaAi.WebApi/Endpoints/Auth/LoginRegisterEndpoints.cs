using Ardalis.GuardClauses;
using FocaAi.Domain.IdentityContext.DTOs;
using FocaAi.Domain.IdentityContext.UseCases;
using FocaAi.Domain.IdentityContext.UseCases.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.OpenApi.Models;

namespace FocaAi.WebApi.Endpoints.Auth
{
    public static class LoginRegisterEndpoints
    {
        public static void MapLoginRegisterEndpoints(this IEndpointRouteBuilder routes)
        {
            var loginRegisterGroup = routes.MapGroup("loginGroup").WithOpenApi();

            /*******************************************************************************************************
             * Register a new user (adding FluentValidator to ensure data integrity from client)
             *******************************************************************************************************/
            loginRegisterGroup.MapPost("/RegisterAsync", async Task<Results<Ok<string>, BadRequest<string>>> (RegisterUserDto registerDto, IAuthService authService) =>
            {
                Guard.Against.Null(registerDto, nameof(registerDto));

                // Directly use the DTO without mapping
            loginRegisterGroup.MapPost("/ResendConfirmationEmailAsync", async Task<Results<Ok<string>, NotFound<string>>> (IAuthService authService, string userName) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var loginRegisterRefreshResponseModel = await authService.RequestConfirmationEmailAsync(userName);

                // convert model to DTO
                var loginRegisterRefreshResponseDto = mapper.Map<LoginRegisterRefreshResponseDto>(loginRegisterRefreshResponseModel);


                // was the email confirmation sent successfully
                if (!loginRegisterRefreshResponseDto.IsStatus) return TypedResults.NotFound(loginRegisterRefreshResponseDto.Message);
                else return TypedResults.Ok(loginRegisterRefreshResponseDto.Message);
            })
            .WithName("ResendConfirmationEmail")
            .WithMetadata(new { Summary = "Request a new user's registered email confirmation", Description = "Request a new email confirmation, to complete registration", Tags = new[] { "Login/Register/Refresh API Library" } });

            /*******************************************************************************************************
             *                      Update User's details (Name, email, phone number for e.g.)                     *
             *******************************************************************************************************/
            loginRegisterGroup.MapPut("/UpdateUserDetailsAsync", async Task<Results<Ok<string>, BadRequest<string>>> (IMapper mapper, HttpContext context, UpdateUserDetailsDto userUpdateDetails, IAuthService authService) =>
            {
                Guard.Against.Null(userUpdateDetails, nameof(userUpdateDetails));

                // convert DTO to Model
                var registerUserModel = mapper.Map<RegisterUserModel>(userUpdateDetails);

                var loginRegisterRefreshResponseModel = await authService.UpdateUserDetailsAsync(context.Request.Cookies["jwtToken"]!, registerUserModel);

                // convert model to DTO
                var loginRegisterRefreshResponseDto = mapper.Map<LoginRegisterRefreshResponseDto>(loginRegisterRefreshResponseModel);

                // was the email confirmation sent successfully
                if (!loginRegisterRefreshResponseDto.IsStatus) return TypedResults.BadRequest(loginRegisterRefreshResponseDto.Message);
                else return TypedResults.Ok(loginRegisterRefreshResponseDto.Message);
            })
            .RequireAuthorization()
            .WithName("UpdateUserDetailsAsync")
            .WithMetadata(new { Summary = "Update user's details", Description = "Update Email, Phone, First Name, Last Name or DOB", Tags = new[] { "Login/Register/Refresh API Library" } });

            /*******************************************************************************************************
            *                     View a User's details (Name, email, phone number for e.g.)                       *
            *******************************************************************************************************/
            loginRegisterGroup.MapGet("/ViewUserDetailsAsync", async Task<Results<Ok<string>, NotFound<string>>> (IMapper mapper, string userName, IAuthService authService) =>
            {
                Guard.Against.Empty(userName, "Username is missing");

                var loginRegisterRefreshResponseModel = await authService.ViewUserDetailsAsync(userName);

                // convert model to DTO
                var loginRegisterRefreshResponseDto = mapper.Map<LoginRegisterRefreshResponseDto>(loginRegisterRefreshResponseModel);

                // was the email confirmation sent successfully
                if (!loginRegisterRefreshResponseDto.IsStatus) return TypedResults.NotFound(loginRegisterRefreshResponseDto.Message);
                else return TypedResults.Ok(loginRegisterRefreshResponseDto.Message);
            })
            .RequireAuthorization()
            .WithName("ViewUserDetailsAsync")
            .WithMetadata(new { Summary = "View user's details", Description = "View Email, Phone, First Name, Last Name, Roles and DOB", Tags = new[] { "Login/Register/Refresh API Library" } });
        }

        private static void VerifyRequestCookiesExist(HttpContext context)
        {
            // verify cookies exist in request
            if (context.Request.Cookies.ContainsKey("jwtToken") && context.Request.Cookies.ContainsKey("jwtRefreshToken"))
            {
                // guard that they are not empty
                Guard.Against.Empty(context.Request.Cookies["jwtToken"], "JWT must not be supplied");
                Guard.Against.Empty(context.Request.Cookies["jwtRefreshToken"], "Refresh token must not be supplied");
            }
            else throw new ArgumentException("JWT Token cookie must be supplied.");
        }
    }
}
