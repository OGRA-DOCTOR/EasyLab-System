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
    public class TestsController : ControllerBase
    {
        private readonly ITestService _svc;
        public TestsController(ITestService svc) { _svc = svc; }

        [HttpGet]
        [Authorize(Policy = "Tests.Read")]
        public async Task<ActionResult<IEnumerable<TestDto>>> Search([FromQuery] string? q)
            => Ok(await _svc.SearchAsync(q ?? string.Empty));

        [HttpGet("{id}")]
        [Authorize(Policy = "Tests.Read")]
        public async Task<IActionResult> Get(Guid id)
        {
            try { return Ok(await _svc.GetByIdAsync(id)); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpPost]
        [Authorize(Policy = "Tests.Create")]
        public async Task<IActionResult> Create([FromBody] TestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Tests.Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] TestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try { await _svc.UpdateAsync(id, dto); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Tests.Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try { await _svc.DeleteAsync(id); return NoContent(); }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
        }
    }
}


