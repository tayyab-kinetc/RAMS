using Business.Dto.Definition;
using Business.Interfaces.Definition;
using Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace Api.Controllers.Definition
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class CityController : ControllerBase
    {
        private readonly ICityService _service;

        public CityController(ICityService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
      => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var user = await _service.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
         
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CityCreateDto dto)
        {

            // var created=await _service.CreateAsync(dto);
            //return CreatedAtAction(nameof(Get), new { id = created.CityId }, created);
            var created = await _service.CreateAsync(dto);

            // Ensure CityId exists
            if (created == null || string.IsNullOrEmpty(created.CityId))
                return BadRequest("City could not be created.");

            return CreatedAtAction(
                nameof(Get),                     // points to GET(id)
                new { id = created.CityId },    // matches [HttpGet("{id}")]
                created
            );

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, [FromBody] CityUpdateDto dto)
        {
           // if (id != dto.CityId) return BadRequest("Id mismatch");
            var updated = await _service.UpdateAsync(id,dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }

}
