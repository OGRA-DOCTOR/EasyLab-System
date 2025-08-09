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
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public InvoiceService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> CreateAsync(InvoiceDto dto)
        {
            var entity = _mapper.Map<Invoice>(dto);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.Invoices.Add(entity);
            await _db.SaveChangesAsync();
            return _mapper.Map<InvoiceDto>(entity);
        }

        public async Task<InvoiceDto> GetByIdAsync(Guid id)
        {
            var entity = await _db.Invoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Invoice {id} not found.");
            return _mapper.Map<InvoiceDto>(entity);
        }

        public async Task<IEnumerable<InvoiceDto>> SearchAsync(string query)
        {
            var q = _db.Invoices.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(query))
            {
                // لا يوجد حقل نصي رئيسي للبحث؛ سنستخدم المعرّف كسلسلة بسيطة
                q = q.Where(x => x.OrderId.ToString().Contains(query));
            }
            var list = await q.OrderByDescending(x => x.UpdatedAt).Take(200).ToListAsync();
            return _mapper.Map<List<InvoiceDto>>(list);
        }

        public async Task UpdateAsync(Guid id, InvoiceDto dto)
        {
            var entity = await _db.Invoices.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null) throw new KeyNotFoundException($"Invoice {id} not found.");
            _mapper.Map(dto, entity);
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _db.Invoices.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null) throw new KeyNotFoundException($"Invoice {id} not found.");
            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}


