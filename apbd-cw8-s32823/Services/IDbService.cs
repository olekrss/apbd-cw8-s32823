using apbd_cw8_s32823.DTOs;

namespace apbd_cw8_s32823.Services;

public interface IDbService
{
    Task<IEnumerable<PCResponseDto>> GetAllPCsAsync();
    Task<PCWithComponentsResponseDto> GetPCWithComponentsByIdAsync(int id);
    Task<PCResponseDto> AddPCAsync(PCRequestDto request);
    Task UpdatePCAsync(int id, PCRequestDto request);
    Task RemovePCByIdAsync(int id);
}