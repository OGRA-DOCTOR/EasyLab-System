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
    public class OrderLineService : IOrderLineService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public OrderLineService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<OrderLineDto> CreateAsync(OrderLineDto dto)
        {
            var entity = _mapper.Map<OrderLine>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.OrderLines.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<OrderLineDto>(entity);
        }

        public async Task<OrderLineDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.OrderLines.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"OrderLine {id} not found.");
            return _mapper.Map<OrderLineDto>(entity);
        }

        public async Task<IEnumerable<OrderLineDto>> SearchAsync(string query)
        {
            var q = _db.OrderLines.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(query))
            {
                q = q.Where(x => x.Status != null && x.Status.Contains(query));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<OrderLineDto>>(list);
        }

        public async Task UpdateAsync(Guid id, OrderLineDto dto)
        {
            var entity = await _db.OrderLines.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"OrderLine {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.OrderLines.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"OrderLine {id} not found.");
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}


