using apbd_cw8_s32823.DTOs;
using apbd_cw8_s32823.Exceptions;
using apbd_cw8_s32823.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw8_s32823.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PCsController : ControllerBase
    {
        private readonly IDbService _dbService;

        public PCsController(IDbService dbService)
        {
            _dbService = dbService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _dbService.GetAllPCsAsync();
            return Ok(result);
        }

        [HttpGet("{id}/components")]
        public async Task<IActionResult> GetByIdWithComponents(int id)
        {
            try
            {
                var result = await _dbService.GetPCWithComponentsByIdAsync(id);
                return Ok(result);
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PCRequestDto request)
        {
            var result = await _dbService.AddPCAsync(request);
            return StatusCode(201, result); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PCRequestDto request)
        {
            try
            {
                await _dbService.UpdatePCAsync(id, request);
                return Ok();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _dbService.RemovePCByIdAsync(id);
                return NoContent();
            }
            catch (NotFoundException)
            {
                return NotFound();
            }
        }
    }
}
