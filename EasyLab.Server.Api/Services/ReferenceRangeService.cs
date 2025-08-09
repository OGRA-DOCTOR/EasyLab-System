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
    public class ReferenceRangeService : IReferenceRangeService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public ReferenceRangeService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<ReferenceRangeDto> CreateAsync(ReferenceRangeDto dto)
        {
            var entity = _mapper.Map<ReferenceRange>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.ReferenceRanges.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<ReferenceRangeDto>(entity);
        }

        public async Task<ReferenceRangeDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.ReferenceRanges.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"ReferenceRange {id} not found.");
            return _mapper.Map<ReferenceRangeDto>(entity);
        }

        public async Task<IEnumerable<ReferenceRangeDto>> SearchAsync(string query)
        {
            var q = _db.ReferenceRanges.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(query))
            {
                q = q.Where(x => x.Gender != null && x.Gender.Contains(query));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<ReferenceRangeDto>>(list);
        }

        public async Task UpdateAsync(Guid id, ReferenceRangeDto dto)
        {
            var entity = await _db.ReferenceRanges.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"ReferenceRange {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.ReferenceRanges.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"ReferenceRange {id} not found.");
            _db.ReferenceRanges.Remove(entity);
            await _db.SaveChangesAsync();
        }
    }
}


