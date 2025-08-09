using EasyLab.Core.DTOs;
using EasyLab.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReferenceRangesController : ControllerBase
    {
        private readonly IReferenceRangeService _svc;
        public ReferenceRangesController(IReferenceRangeService svc) { _svc = svc; }

        [HttpGet]
        [Authorize(Policy = "ReferenceRanges.Read")]
        public async Task<ActionResult<IEnumerable<ReferenceRangeDto>>> Search([FromQuery] string? q)
            => Ok(await _svc.SearchAsync(q ?? string.Empty));

        [HttpGet("{id}")]
        [Authorize(Policy = "ReferenceRanges.Read")]
        public async Task<IActionResult> Get(Guid id)
        {
            try { return Ok(await _svc.GetByIdAsync(id)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        [Authorize(Policy = "ReferenceRanges.Create")]
        public async Task<IActionResult> Create([FromBody] ReferenceRangeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "ReferenceRanges.Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ReferenceRangeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try { await _svc.UpdateAsync(id, dto); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "ReferenceRanges.Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try { await _svc.DeleteAsync(id); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
    }
}


