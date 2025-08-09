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
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public OrderService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<OrderDto> CreateAsync(OrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.Orders.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<OrderDto>(entity);
        }

        public async Task<OrderDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.Orders
                .AsNoTracking()
                .Include(o => o.OrderLines)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Order {id} not found.");
            return _mapper.Map<OrderDto>(entity);
        }

        public async Task<IEnumerable<OrderDto>> SearchAsync(string query)
        {
            var q = _db.Orders.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(query))
            {
                q = q.Where(x => x.Status != null && x.Status.Contains(query));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<OrderDto>>(list);
        }

        public async Task UpdateAsync(Guid id, OrderDto dto)
        {
            var entity = await _db.Orders.Include(o => o.OrderLines).FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Order {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Orders.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"Order {id} not found.");
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}


