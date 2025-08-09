using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IReferenceRangeService
    {
        Task<ReferenceRangeDto> CreateAsync(ReferenceRangeDto dto);
        Task<ReferenceRangeDto> GetByIdAsync(Guid id);
        Task<IEnumerable<ReferenceRangeDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, ReferenceRangeDto dto);
        Task DeleteAsync(Guid id);
    }
}


