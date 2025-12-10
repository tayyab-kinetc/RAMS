using Business.Dto.Definition.Region_;
using Business.Interfaces.Definition.Region_;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RegionController : ControllerBase
{
    private readonly IRegionService _service;

    public RegionController(IRegionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var region = await _service.GetByIdAsync(id);
        if (region == null) return NotFound();
        return Ok(region);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRegionDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.RegionID }, created);
    }
   

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateRegionDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
