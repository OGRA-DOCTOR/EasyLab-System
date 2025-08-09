// --- بداية الكود الكامل والنهائي لملف PatientService.cs ---

using AutoMapper;
using EasyLab.Core.DTOs;
using EasyLab.Core.Interfaces;
using EasyLab.Core.Models;
using EasyLab.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EasyLab.Server.Api.Services
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public PatientService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<PatientDto> CreateAsync(PatientDto dto)
        {
            var entity = _mapper.Map<Patient>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.Patients.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<PatientDto>(entity);
        }

        // تم تصحيح هذه الدالة بالكامل لتلتزم بالواجهة
        public async Task<PatientDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.Patients
                                  .AsNoTracking()
                                  .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            // إذا لم يتم العثور على المريض، سنرمي استثناء بدلاً من إعادة null
            if (entity == null)
            {
                // هذا يخبر المستدعي أن المريض غير موجود.
                throw new KeyNotFoundException($"Patient with ID {id} not found.");
            }

            // إذا تم العثور عليه، سنقوم بالتحويل والإعادة، وهذا يضمن أننا نعيد دائمًا PatientDto
            return _mapper.Map<PatientDto>(entity);
        }

        public async Task<IEnumerable<PatientDto>> SearchAsync(string q)
        {
            var query = _db.Patients.Where(p => !p.IsDeleted).AsNoTracking();

            if (!string.IsNullOrEmpty(q))
            {
                // هذا التصحيح يظل كما هو للتعامل مع احتمالية أن يكون الهاتف null
                query = query.Where(p =>
                    p.FirstName.Contains(q) ||
                    p.LastName.Contains(q) ||
                    (p.Phone != null && p.Phone.Contains(q))
                );
            }

            var list = await query
                .OrderByDescending(p => p.UpdatedAt)
                .Take(200)
                .ToListAsync();

            return _mapper.Map<List<PatientDto>>(list);
        }

        public async Task UpdateAsync(Guid id, PatientDto dto)
        {
            var entity = await _db.Patients.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (entity == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} not found.");
            }

            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Patients.FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} not found.");
            }

            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}

// --- نهاية الكود الكامل والنهائي لملف PatientService.cs ---