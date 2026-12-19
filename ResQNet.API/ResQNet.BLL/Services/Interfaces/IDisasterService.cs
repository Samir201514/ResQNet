using System;
using System.Collections.Generic;
using System.Text;
using ResQNet.BLL.DTOs.Disasters;

namespace ResQNet.BLL.Services.Interfaces
{
    public interface IDisasterService
    {
        Task<DisasterResponseDto> CreateAsync(
            CreateDisasterDto dto, int organizationId);

        Task<DisasterResponseDto?> GetByIdAsync(int id);

        Task<List<DisasterResponseDto>> GetByOrganizationAsync(
            int organizationId);

        Task<List<DisasterResponseDto>> GetPublishedAsync();

        Task<bool> UpdateAsync(
            int id, UpdateDisasterDto dto, int organizationId);

        Task<bool> PublishAsync(int id, int organizationId);
    }
}