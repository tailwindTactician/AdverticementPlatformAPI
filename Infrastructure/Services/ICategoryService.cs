using Application.DTOs;
using Domain.Dtos;
using Domain.Response;

namespace Infrastructure.Services
{
    public interface ICategoryService
    {
        Task<Response<List<CategoryDto>>> GetAllAsync();
        Task<Response<CategoryDto>> GetByIdAsync(int id);
        Task<Response<CategoryDto>> CreateAsync(CategoryDto dto);
        Task<Response<string>> UpdateAsync(int id, CategoryDto dto);
        Task<Response<string>> DeleteAsync(int id);
    }
}