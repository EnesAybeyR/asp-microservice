using AutoMapper;
using Azure.Core.Pipeline;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Data;
using PlatformService.Dtos;
using PlatformService.Models;

namespace PlatformService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformsController : ControllerBase
    {
        private readonly IPlatformRepo _repo;
        private readonly IMapper _mapper;

        public PlatformsController(IPlatformRepo repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        [HttpGet]
        public ActionResult<IEnumerable<PlatformReadDto>> GetPlatforms()
        {
            var platformItems = _repo.GetAllPlatforms();
            if(platformItems != null)
            {
                return Ok(_mapper.Map<IEnumerable<PlatformReadDto>>(platformItems));
            }
            else
            {
                return BadRequest("There is no item in platforms");
            }
        }
        
        [HttpGet("getbyid/{id}",Name = "GetPlatformById")]
        public ActionResult<PlatformReadDto> GetPlatformById(int id)
        {
            var platformItem = _repo.GetPlatformById(id:id);
            if(platformItem!= null)
            {
                return Ok(_mapper.Map<PlatformReadDto>(platformItem));
            }
             else
            {
                return NotFound("There is no item with this id");
            }
            
        }
        [HttpPost]
        public ActionResult<PlatformReadDto> CreatePlatform(PlatformCreateDto createDto)
        {
            var platformModel = _mapper.Map<Platform>(createDto);
            _repo.CreatePlatform(plat:platformModel);
            _repo.SaveChanges();
            var platformReadDto = _mapper.Map<PlatformReadDto>(platformModel); 
            if(platformReadDto != null)
            {
                return CreatedAtRoute(nameof(GetPlatformById), new {Id = platformReadDto.Id},platformReadDto);
            }
            else
            {
                return BadRequest("Platform couldnt create");
            }

        }

    }
}
