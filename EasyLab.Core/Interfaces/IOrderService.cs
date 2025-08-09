using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateAsync(OrderDto dto);
        Task<OrderDto> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, OrderDto dto);
        Task DeleteAsync(Guid id);
    }
}


