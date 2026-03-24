using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalksApi.Models.Domains;
using NZWalksApi.Models.DTOs;
using NZWalksApi.Repositories;

namespace NZWalksApi.Controllers
{
    [ApiController]
    [Route("Controller")]
    public class WalkController : Controller
    {
        private readonly IWalksRepos walksRepos;
        private readonly IMapper mapper;

        public WalkController(IWalksRepos walksRepos, IMapper mapper)
        {
            this.walksRepos = walksRepos;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWlaksAsync()
        {
            //fetch data from database
            var walkDomain = await walksRepos.GetAllAsync();
            //convert domanins walks to dto walks
            var walksDto = mapper.Map<List<Models.DTOs.WalkDtocs>>(walkDomain);
            // return response

            return Ok(walksDto);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        [ActionName("GetAllWlaksAsync")]
        public async Task<IActionResult> GetAllWlaksAsync(Guid id)
        {
            // Get walk Object from the DB
            var walkDomain = await walksRepos.GetWalkAsync(id);
            //Convert the domain object to Dto
            var walksDto = mapper.Map<Models.DTOs.WalkDtocs>(walkDomain);
            // return response
            return Ok(walkDomain);
        }

        [HttpPost]
        public async Task<IActionResult> AddWalkAsync([FromBody] Models.DTOs.AddWalkReq addWalkReq)
        {
            // CONVERT THE DTO TO THE DOMAIN OBJECT
            var walkDomain = new Models.Domains.Walk
            {
                Length = addWalkReq.Length,
                Name = addWalkReq.Name,
                RegionId = addWalkReq.RegionId,
                WalkDifficultyId = addWalkReq.WalkDifficultyId

            };

            // PASSS DOMAIN OBJECT TO REPOSITORY
            walkDomain = await walksRepos.AddAsync(walkDomain);
            // CONVERT THE DOMAIN OBJECT BACK TO DTO
            var walkDto = new Models.DTOs.WalkDtocs
            {
                Id = walkDomain.Id,
                Name = walkDomain.Name,
                Length = walkDomain.Length,
                RegionId = walkDomain.RegionId,// this should be from the db then only they are woroking 
                WalkDifficultyId = walkDomain.WalkDifficultyId // this property should also be from the db so that it maches and ad the 
            };
            // SEND DTO RESPONSE BACK TO CLIENT 
            return CreatedAtAction(nameof(GetAllWlaksAsync), new { id = walkDto.Id }, walkDto);

        }

        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateWlaksAsync([FromRoute] Guid id, [FromBody] UpdateWalkReq updateWalkReq)
        {
            // convert dto to domain object
            var walkDomain = new Models.Domains.Walk
            {
                Length = updateWalkReq.Length,
                Name = updateWalkReq.Name,
                RegionId = updateWalkReq.RegionId,
                WalkDifficultyId = updateWalkReq.WalkDifficultyId

            };
            var result = await walksRepos.UpdateAsync(id, walkDomain);
            // passs details to repos---get domain object in reposne (or null)
            if (result == null)
            {   // handel null (not found)
                return NotFound("The Id you passses has no walks");
            }

            // convert back domain object to dto
            var walkDto = new Models.DTOs.WalkDtocs
            {
                Id = walkDomain.Id,
                Name = walkDomain.Name,
                Length = walkDomain.Length,
                RegionId = walkDomain.RegionId,// this should be from the db then only they are woroking 
                WalkDifficultyId = walkDomain.WalkDifficultyId // this property should also be from the db so that it maches and ad the 
            };
            return Ok(walkDto);




            // return reponse
        }
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteWalk(Guid id)
        {
            var walkDomain = await walksRepos.DeleteAsync(id);
            if (walkDomain == null)
            {
                return NotFound("Not found data to delte");
            }
            mapper.Map<Models.DTOs.WalkDtocs>(walkDomain);
            return Ok(walkDomain);
        }
        
    }
}
