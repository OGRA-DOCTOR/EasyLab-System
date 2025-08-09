using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceDto> CreateAsync(InvoiceDto dto);
        Task<InvoiceDto> GetByIdAsync(Guid id);
        Task<IEnumerable<InvoiceDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, InvoiceDto dto);
        Task DeleteAsync(Guid id);
    }
}


