using FluentValidation;
using NZWalksApi.Models.DTOs;
using System.Data;

namespace NZWalksApi.Validator
{
    public class LoginrequestValidator:AbstractValidator<Models.DTOs.LoginRequest>
    {
        public LoginrequestValidator()
        {
            RuleFor(x => x.UserName).NotEmpty();
            RuleFor(x => x.UserName).NotEmpty();


        }
    }
}
