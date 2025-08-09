using EasyLab.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Core.Interfaces
{
    public interface IPatientService
    {
        Task<PatientDto> CreateAsync(PatientDto dto);
        Task<PatientDto> GetByIdAsync(Guid id);
        Task<IEnumerable<PatientDto>> SearchAsync(string query);
        Task UpdateAsync(Guid id, PatientDto dto);
        Task DeleteAsync(Guid id);
    }
}