using AutoMapper;

namespace NZWalksApi.Profiles
{
    public class RegionProfiles :Profile
    {
        public RegionProfiles()
        {
            CreateMap<Models.Domains.Region, Models.DTOs.RegionDtos>();
            //    .ReverseMap() //.reverse 
            //    .ForMember(dest=>dest.Id,options=>options.MapFrom(scr=> scr.Id));// this is how we will be doing the mapping if the name of the properties were different but in this case the name were same
            //// if the name of the properties were not same then when we need to mapp the the properies with the 

        }
    }
}
