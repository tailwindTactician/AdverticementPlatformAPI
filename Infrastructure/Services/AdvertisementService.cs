using Domain.Dtos;
using Domain.Entities;
using Domain.Response;
using Microsoft.EntityFrameworkCore;
using System.Net;
using Application.DTOs;

namespace Infrastructure.Services
{
    public class AdvertisementService : IAdvertisementService
    {
        private readonly ApplicationDbContext _context;

        public AdvertisementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Response<List<AdvertisementDto>>> GetAllAsync()
        {
            var ads = await _context.Advertisements
                .Where(a => a.IsActive)
                .Select(a => new AdvertisementDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    Price = a.Price,
                    CreatedAt = a.CreatedAt,
                    UserId = a.UserId,
                    CategoryId = a.CategoryId
                })
                .ToListAsync();

            return new Response<List<AdvertisementDto>>(ads);
        }

        public async Task<Response<AdvertisementDto>> GetByIdAsync(int id)
        {
            var ad = await _context.Advertisements
                .FirstOrDefaultAsync(a => a.Id == id && a.IsActive);

            if (ad == null)
                return new Response<AdvertisementDto>(HttpStatusCode.NotFound, "Объявление не найдено");

            var dto = new AdvertisementDto
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,
                CreatedAt = ad.CreatedAt,
                UserId = ad.UserId,
                CategoryId = ad.CategoryId
            };

            return new Response<AdvertisementDto>(dto);
        }

        public async Task<Response<AdvertisementDto>> CreateAsync(CreateAdvertisementDto dto, string userId)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists)
                return new Response<AdvertisementDto>(HttpStatusCode.BadRequest, "Категория не существует");

            var ad = new Advertisement
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                ExpiresAt = dto.ExpiresAt ?? DateTime.UtcNow.AddDays(30) // <-- Добавлено: срок активности
            };

            _context.Advertisements.Add(ad);
            await _context.SaveChangesAsync();

            var resultDto = new AdvertisementDto
            {
                Id = ad.Id,
                Title = ad.Title,
                Description = ad.Description,
                Price = ad.Price,
                CreatedAt = ad.CreatedAt,
                UserId = userId,
                CategoryId = ad.CategoryId
            };

            return new Response<AdvertisementDto>(resultDto);
        }

        public async Task<Response<string>> UpdateAsync(int id, UpdateAdvertisementDto dto, string userId, IList<string> roles)
        {
            var ad = await _context.Advertisements.FindAsync(id);

            if (ad == null || !ad.IsActive)
                return new Response<string>(HttpStatusCode.NotFound, "Объявление не найдено");

            if (ad.UserId != userId && !roles.Contains("Admin") && !roles.Contains("Moderator"))
                return new Response<string>(HttpStatusCode.Forbidden, "Нет прав на редактирование");

            ad.Title = dto.Title;
            ad.Description = dto.Description;
            ad.Price = dto.Price;
            ad.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Объявление обновлено");
        }

        public async Task<Response<string>> DeleteAsync(int id, string userId, IList<string> roles)
        {
            var ad = await _context.Advertisements.FindAsync(id);

            if (ad == null)
                return new Response<string>(HttpStatusCode.NotFound, "Объявление не найдено");

            if (ad.UserId != userId && !roles.Contains("Admin") && !roles.Contains("Moderator"))
                return new Response<string>(HttpStatusCode.Forbidden, "Нет прав на удаление");

            ad.IsActive = false;
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Объявление деактивировано");
        }
    }
}