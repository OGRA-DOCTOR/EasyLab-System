using EasyLab.Core.DTOs;
using Refit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyLab.Client.Desktop.Services.Api
{
    public interface IPatientsApi
    {
        [Get("api/patients")]
        Task<IEnumerable<PatientDto>> SearchAsync([Query] string? q = null);

        [Get("api/patients/{id}")]
        Task<PatientDto> GetAsync(Guid id);

        [Post("api/patients")]
        Task<PatientDto> CreateAsync([Body] PatientDto dto);

        [Put("api/patients/{id}")]
        Task UpdateAsync(Guid id, [Body] PatientDto dto);

        [Delete("api/patients/{id}")]
        Task DeleteAsync(Guid id);
    }
}


