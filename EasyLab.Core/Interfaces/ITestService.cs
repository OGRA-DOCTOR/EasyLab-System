using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface ITestService
    {
        Task<TestDto> CreateAsync(TestDto dto);
        Task<TestDto> GetByIdAsync(Guid id);
        Task<IEnumerable<TestDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, TestDto dto);
        Task DeleteAsync(Guid id);
    }
}


