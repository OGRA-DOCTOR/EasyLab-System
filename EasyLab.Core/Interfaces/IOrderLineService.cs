using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IOrderLineService
    {
        Task<OrderLineDto> CreateAsync(OrderLineDto dto);
        Task<OrderLineDto> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderLineDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, OrderLineDto dto);
        Task DeleteAsync(Guid id);
    }
}


