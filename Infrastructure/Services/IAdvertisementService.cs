using Application.DTOs;
using Domain.Dtos;
using Domain.Response;

namespace Infrastructure.Services
{
    public interface IAdvertisementService
    {
        Task<Response<List<AdvertisementDto>>> GetAllAsync();
        Task<Response<AdvertisementDto>> GetByIdAsync(int id);
        Task<Response<AdvertisementDto>> CreateAsync(CreateAdvertisementDto dto, string userId);
        Task<Response<string>> UpdateAsync(int id, UpdateAdvertisementDto dto, string userId, IList<string> roles);
        Task<Response<string>> DeleteAsync(int id, string userId, IList<string> roles);
    }
}