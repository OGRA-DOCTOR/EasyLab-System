using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IInventoryItemService
    {
        Task<InventoryItemDto> CreateAsync(InventoryItemDto dto);
        Task<InventoryItemDto> GetByIdAsync(Guid id);
        Task<IEnumerable<InventoryItemDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, InventoryItemDto dto);
        Task DeleteAsync(Guid id);
    }
}


