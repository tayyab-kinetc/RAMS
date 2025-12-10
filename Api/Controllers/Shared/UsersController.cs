using Business.Dto.Shared;
using Business.Interfaces.Shared;
using Common.Helpers.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class UsersController : ControllerBase
    {
        private readonly IUserService _svc;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService svc, ILogger<UsersController> logger)
        {
            _svc = svc;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
       // [RequirePermission("Users.Read")] 
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
            => Ok(await _svc.GetUsersAsync(cancellationToken));

        [HttpGet("{id:int}")]
        //[RequirePermission("Users.Read")]
        [AllowAnonymous]
        public async Task<IActionResult> Get([FromRoute] int id, CancellationToken cancellationToken)
        {
            var user = await _svc.GetUserAsync(id, cancellationToken);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        // [RequirePermission("Users.Create")] 
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] UserDto dto, CancellationToken cancellationToken)
        {
            var created = await _svc.CreateUserAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        // [RequirePermission("Users.Update")] 
        [AllowAnonymous]
        public async Task<IActionResult> Update(int id, [FromBody] UserDto dto, CancellationToken cancellationToken)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var updated = await _svc.UpdateUserAsync(dto, cancellationToken);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        // [RequirePermission("Users.Delete")] 
        [AllowAnonymous]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _svc.DeleteUserAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
