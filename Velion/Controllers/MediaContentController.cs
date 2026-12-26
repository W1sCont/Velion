using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
}