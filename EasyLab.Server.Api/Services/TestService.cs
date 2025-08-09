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
    public class TestService : ITestService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public TestService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<TestDto> CreateAsync(TestDto dto)
        {
            var entity = _mapper.Map<Test>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.Tests.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<TestDto>(entity);
        }

        public async Task<TestDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.Tests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Test {id} not found.");
            return _mapper.Map<TestDto>(entity);
        }

        public async Task<IEnumerable<TestDto>> SearchAsync(string query)
        {
            var q = _db.Tests.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(query))
            {
                q = q.Where(x => x.Name.Contains(query) || (x.Code != null && x.Code.Contains(query)));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<TestDto>>(list);
        }

        public async Task UpdateAsync(Guid id, TestDto dto)
        {
            var entity = await _db.Tests.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Test {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Tests.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"Test {id} not found.");
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}


