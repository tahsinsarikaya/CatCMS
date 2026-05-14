using CatCMS.ContentService.Application.DTOs;
using CatCMS.ContentService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CatCMS.ContentService.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContentsController : ControllerBase
    {
        private readonly IContentService _contentService;

        public ContentsController(IContentService contentService)
        {
            _contentService = contentService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ContentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var contents = await _contentService.GetAllAsync();
            return Ok(contents);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ContentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var content = await _contentService.GetByIdAsync(id);
            return Ok(content);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ContentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateContentDto dto)
        {
            var created = await _contentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ContentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContentDto dto)
        {
            var updated = await _contentService.UpdateAsync(id, dto);
            return Ok(updated);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _contentService.DeleteAsync(id);
            return NoContent();
        }
    }
}