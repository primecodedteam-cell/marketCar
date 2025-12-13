using CarsMarket.Application.Interfaces;
using CarsMarket.Infrastructure.Data.Context;
using CarsMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarsMarket.Infrastructure.Repositories;

public class BrandRepository : IBrandRepository
{
    private readonly VehicleMarketplaceContext _context;

    public BrandRepository(VehicleMarketplaceContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        return await _context.Brands.ToListAsync();
    }

    public async Task<Brand?> GetByIdAsync(int id)
    {
        return await _context.Brands.FindAsync(id);
    }

    public async Task AddAsync(Brand brand)
    {
        await _context.Brands.AddAsync(brand);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}