using EasyLab.Core.DTOs;
using EasyLab.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _svc;

        public PatientsController(IPatientService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        [Authorize(Policy = "Patients.Read")]
        public async Task<IActionResult> Search([FromQuery] string? q) // جعل q قابلاً للقيمة الفارغة
        {
            return Ok(await _svc.SearchAsync(q ?? string.Empty)); // تمرير سلسلة فارغة إذا كان q فارغًا
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "Patients.Read")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var p = await _svc.GetByIdAsync(id);
                return Ok(p);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message); // إرجاع رسالة الخطأ
            }
        }

        [HttpPost]
        [Authorize(Policy = "Patients.Create")]
        public async Task<IActionResult> Create([FromBody] PatientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "Patients.Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] PatientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                await _svc.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "Patients.Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _svc.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}