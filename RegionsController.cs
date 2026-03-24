using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NZWalksApi.Models.Domains;
using NZWalksApi.Models.DTOs;
using NZWalksApi.Repositories;
using System.Runtime.InteropServices;

namespace NZWalksApi.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    [Authorize]//Giving this etrebute you have to provide the valide token to get the data 
    public class RegionsController : Controller
    {
        private readonly IRegionRepo regionRepo;
        private readonly IMapper autoMapper;

        public RegionsController(IRegionRepo regionRepo,IMapper autoMapper)
        {
            this.regionRepo = regionRepo;
            this.autoMapper = autoMapper;
        }

        [HttpGet]
        public async Task<IActionResult>GetAllRegions()
        {
            var regions = await regionRepo.GetAllAsync();
            // return DTO regions 
            // here the mpping of the 
            //var regionDTO = new List<Models.DTOs.RegionDtos>();
            //regions.ToList().ForEach(Domainregions =>
            //{
            //    var regionDTOs = new Models.DTOs.RegionDtos()
            //    {
            //        Id = Domainregions.Id,
            //        Code = Domainregions.Code,
            //        Name = Domainregions.Name,
            //        Area = Domainregions.Area,
            //        Lat = Domainregions.Lat,
            //        Long = Domainregions.Long,
            //        Population = Domainregions.Population,

            //    };
            //    regionDTO.Add(regionDTOs);
            //});// these mapping can me done by the automapper nuget package that will map the object automatically

            var regionResp= autoMapper.Map<List<Models.DTOs.RegionDtos>> (regions);
            return Ok(regionResp);
        }
        [HttpGet]
        [Route("{id:guid}")]// this is for projection and it also don't need validation
        [ActionName("GetAllRegionAsync")]
        public async Task<IActionResult> GetAllRegionAsync(Guid id)
        {
            var region = await regionRepo.GetAsync(id);
            if(region ==null)
            {
                return BadRequest();
            }
            var regionDtoResp = autoMapper.Map<Models.DTOs.RegionDtos>(region);
            return Ok(regionDtoResp);
        }

        [HttpPost]
        public async Task<IActionResult> AddRegionsAsync(RegionRequest regionRequest)
        {
            // validate the request 
            // here we use the validation through the fluient validation and then it will automatically 
           //if(!ValidateAddRegionsAsync(regionRequest))
           // {
           //     return BadRequest(ModelState);// her it will bind the error for the bad request 
           // }
            // request to domain model
            var region = new Models.Domains.Region()
            {
                Code = regionRequest.Code,
                Lat = regionRequest.Lat,
                Long = regionRequest.Long,
                Name = regionRequest.Name,
                Population = regionRequest.Population,
                Area = regionRequest.Area,
            };

            // pass details to the repository
            region = await regionRepo.AddAsync(region);

            // then convert the data back to DTO
            var regionDto = new Models.DTOs.RegionDtos()
            {
                Id = region.Id,          // ✅ map from domain object
                Code = region.Code,
                Lat = region.Lat,
                Long = region.Long,
                Name = region.Name,
                Population = region.Population,
                Area = region.Area,
            };

            return CreatedAtAction(nameof(GetAllRegionAsync), new { id = regionDto.Id }, regionDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteRegionAsync(Guid id)
        {
            //GET REGION FROM THE DB
            var region = await regionRepo.DeleteAsync(id);
            //IF NULL NOTFOUND
            if (region == null)
            {
                return NotFound();
            }
            //CONVERT REPONSE BACK TO DTO
            var regionDtoResp = autoMapper.Map<Models.DTOs.RegionDtos>(region);
            // RETURN OK RESPONSE 
            return Ok(regionDtoResp);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateRegionAsync([FromQuery]Guid id, [FromBody]UpdateRegionRequest updateRegionRequest)
        {
            if(!ValidateUpdateRegionAsync(updateRegionRequest))
            {
                return BadRequest(ModelState);
            }

            // convert dto to domain model
            var region = new Models.Domains.Region()
            {
                Code = updateRegionRequest.Code,
                Lat = updateRegionRequest.Lat,
                Long = updateRegionRequest.Long,
                Name = updateRegionRequest.Name,
                Population = updateRegionRequest.Population,
                Area = updateRegionRequest.Area,
            };
            // then update region using repository
            region = await regionRepo.UpdateAsync(id, region);


            // if null then notfound
            if (region == null) { return NotFound(); }
            // convert domanin back to dto
            var regionDto = new Models.DTOs.RegionDtos()
            {
                Id = region.Id,          // ✅ map from domain object
                Code = region.Code,
                Lat = region.Lat,
                Long = region.Long,
                Name = region.Name,
                Population = region.Population,
                Area = region.Area,
            };
            // return the ok response 
            return Ok(regionDto);


        }
        private bool ValidateUpdateRegionAsync(UpdateRegionRequest updateRegionRequest)
        {
            if (updateRegionRequest == null)
            {
                ModelState.AddModelError(nameof(updateRegionRequest), $"{nameof(updateRegionRequest)} cannot be null or empty or white space."); //this is how we addd the validation if there is any issue or any thing then make sure that this is how things will be working for the validation.
                return false;
            }
            if (string.IsNullOrEmpty(updateRegionRequest.Code))
            {
                // model state is inbuild in asp.net that will be used 
                ModelState.AddModelError(nameof(updateRegionRequest.Code), $"{nameof(updateRegionRequest.Code)} cannot be null or empty or white space.");
                return false;
            }
            if (string.IsNullOrEmpty(updateRegionRequest.Name))
            {
                // model state is inbuild in asp.net that will be used 
                ModelState.AddModelError(nameof(updateRegionRequest.Name), $"{nameof(updateRegionRequest.Name)} cannot be null or empty or white space.");
            }
            return true;
        }

        // the validation method to check the data that whether its null or not  
        private bool ValidateAddRegionsAsync(RegionRequest regionRequest)// greate the validation for the another controllers aswell and make sure that the vlidation is done for the evry controllerlike this you have to write the code for the validation.
        {
            if(regionRequest == null)
            {
                ModelState.AddModelError(nameof(regionRequest), $"{nameof(regionRequest)} cannot be null or empty or white space.");
                return false;
            }
            if (string.IsNullOrEmpty(regionRequest.Code))
            {
                // model state is inbuild in asp.net that will be used 
                ModelState.AddModelError(nameof(regionRequest.Code), $"{nameof(regionRequest.Code)} cannot be null or empty or white space.");
            }
            if (string.IsNullOrEmpty(regionRequest.Name))
            {
                // model state is inbuild in asp.net that will be used 
                ModelState.AddModelError(nameof(regionRequest.Name), $"{nameof(regionRequest.Name)} cannot be null or empty or white space.");
            }
            // and do same for the other properies aswell so that you know how to do the things 
            if (ModelState.ErrorCount > 0) { return false; }

            return true;
        }
    }
}
