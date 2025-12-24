using Domain.Dtos;
using Domain.Entities;
using Domain.Response;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Application.DTOs;

namespace Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;

        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Response<List<CategoryDto>>> GetAllAsync()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();

            return new Response<List<CategoryDto>>(categories);
        }

        public async Task<Response<CategoryDto>> GetByIdAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return new Response<CategoryDto>(HttpStatusCode.NotFound, "Категория не найдена");

            var dto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return new Response<CategoryDto>(dto);
        }

        public async Task<Response<CategoryDto>> CreateAsync(CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            var result = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return new Response<CategoryDto>(result);
        }

        public async Task<Response<string>> UpdateAsync(int id, CategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return new Response<string>(HttpStatusCode.NotFound, "Категория не найдена");

            category.Name = dto.Name;

            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Категория обновлена");
        }

        public async Task<Response<string>> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return new Response<string>(HttpStatusCode.NotFound, "Категория не найдена");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Категория удалена");
        }
    }
}