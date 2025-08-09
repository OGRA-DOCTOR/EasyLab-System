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
    public class InventoryItemService : IInventoryItemService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public InventoryItemService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<InventoryItemDto> CreateAsync(InventoryItemDto dto)
        {
            var entity = _mapper.Map<InventoryItem>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.InventoryItems.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<InventoryItemDto>(entity);
        }

        public async Task<InventoryItemDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.InventoryItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"InventoryItem {id} not found.");
            return _mapper.Map<InventoryItemDto>(entity);
        }

        public async Task<IEnumerable<InventoryItemDto>> SearchAsync(string query)
        {
            var q = _db.InventoryItems.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(query))
            {
                q = q.Where(x => x.Name.Contains(query) || (x.Code != null && x.Code.Contains(query)));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<InventoryItemDto>>(list);
        }

        public async Task UpdateAsync(Guid id, InventoryItemDto dto)
        {
            var entity = await _db.InventoryItems.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"InventoryItem {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.InventoryItems.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"InventoryItem {id} not found.");
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}


