using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Application.DTO;

namespace Velion.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaContentController(IMediaContentService mediaContentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await mediaContentService.GetAllMediaContentsAsync();
        return Ok(new { items });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await mediaContentService.GetMediaContentByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MediaContentDTO mediaContentDTO)
    {
        await mediaContentService.AddMediaContentAsync(mediaContentDTO);
        return CreatedAtAction(nameof(GetById), new { id = mediaContentDTO.Id }, mediaContentDTO);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] MediaContentDTO mediaContentDTO)
    {
        if (id != mediaContentDTO.Id)
        {
            return BadRequest();
        }

        await mediaContentService.UpdateMediaContentAsync(mediaContentDTO);
        return Ok(mediaContentDTO);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await mediaContentService.DeleteMediaContentAsync(id);
        return NoContent();
    }
}