using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalksApi.Models.Domains;
using NZWalksApi.Models.DTOs;
using NZWalksApi.Repositories;

namespace NZWalksApi.Controllers
{
    [ApiController]
    [Route("[controller]")]// if the [] not there in the control then also the application will not work and it will give you the 500 external error so make sure small mistakes will not be there.
    public class WalkDifficultyController : Controller
    {
        private readonly IWalkDifficultyRepo walkDifficultyRepo;
        private readonly IMapper mapper;

        public WalkDifficultyController(IWalkDifficultyRepo walkDifficultyRepo,IMapper mapper)
        {
            this.walkDifficultyRepo = walkDifficultyRepo;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWalkDifficulty()
        {
            var walkDiff = await walkDifficultyRepo.GetAllAsync();
            var walkDiffDto = mapper.Map<List<Models.DTOs.WalkDifficultDto>>(walkDiff);
            return Ok(walkDiffDto);
        }


        [HttpPost]
        public async Task<IActionResult> AddWalkDifficultyAsync(Models.DTOs.WalkDiffReq walkDiffReq)
        {
            // request to domain model
            var walkDifficultyDomain = new Models.Domains.WalkDifficulty()
            {
                Code = walkDiffReq.Code,
            };

            // pass details to the repository
            walkDifficultyDomain = await walkDifficultyRepo.AddWalkDifficulty(walkDifficultyDomain);
            var walkdiffDto = mapper.Map<Models.DTOs.WalkDifficultDto>(walkDifficultyDomain);
            return CreatedAtAction(nameof(GetWalkDifficultyById), new { id = walkdiffDto.Id }, walkdiffDto);
            //if(walkDifficultyDomain == null)
            //{

            //}

            //// then convert the data back to DTO
            //var regionDto = new Models.DTOs.WalkDifficulty()
            //{
            //    Id = region.Id,          // ✅ map from domain object
            //    Code = region.Code,
            //    Lat = region.Lat,
            //    Long = region.Long,
            //    Name = region.Name,
            //    Population = region.Population,
            //    Area = region.Area,
            //};

            //return CreatedAtAction(nameof(GetAllRegionAsync), new { id = regionDto.Id }, regionDto);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetWalkDifficultyById")]
        public async Task<IActionResult> GetWalkDifficultyById(Guid id)
        {
            
            var walkDiff = await walkDifficultyRepo.GetWalkDifficulty(id);
            if (walkDiff == null) { return NotFound(); }

           var walkDiffDto =  mapper.Map<Models.DTOs.WalkDifficultDto>(walkDiff);
            return Ok(walkDiffDto);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetWalkDifficultyById(Guid id,Models.DTOs.UpdateWalkDiffReq updateWalkDiffReq)
        {
            var walkDifficultyDomain = new Models.Domains.WalkDifficulty()
            {
                Code = updateWalkDiffReq.Code,
            };
            walkDifficultyDomain = await walkDifficultyRepo.UpdateWalkDifficulty( id,walkDifficultyDomain);
            if (walkDifficultyDomain == null) { return NotFound(); }
            var walkdiffDto = mapper.Map<Models.DTOs.WalkDifficultDto>(walkDifficultyDomain);
            return Ok(walkdiffDto);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteWalkDifficultyById(Guid id)
        {
            var result = await walkDifficultyRepo.DeleteWalkDifficulty(id);
            if (result == null)
            {
                return NotFound();
            }

            var walkdiffDto = mapper.Map<Models.DTOs.WalkDifficultDto>(result);
            return Ok(walkdiffDto);
        }

    }
}
