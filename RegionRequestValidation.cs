using FluentValidation;
using NZWalksApi.Models.DTOs;

namespace NZWalksApi.Validator
{
    public class RegionRequestValidation:AbstractValidator<RegionRequest>
    {
        // it will do some validation and then we will be abel to know that wherther we need to send the bad request or not first the validation will be done 

        public RegionRequestValidation()// creating the constructor and there we will be adding the rules 
        {
            RuleFor(x => x.Code).NotEmpty(); // fluiet validation is hadendeling 
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Area).GreaterThan(0);
            RuleFor(x => x.Population).GreaterThan(0);
        }
    }
}
// for the another control create the validation for the another controller and in the abstract alidation please make sure that you addded the object that is passsed in th post request and checl for the validation of not empty not null 
// mention everything their.