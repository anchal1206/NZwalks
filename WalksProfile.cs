using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;

namespace NZWalksApi.Profiles
{
    public class WalksProfile :Profile// here you have to inherit it with this profile if you are using the walks profile
    {
        public WalksProfile()
        {

            CreateMap<Models.Domains.Walk, Models.DTOs.WalkDtocs>().ReverseMap();

            CreateMap<Models.Domains.WalkDifficulty, Models.DTOs.WalkDifficultDto>().ReverseMap();
        }
    }
}
