using CarsMarket.Application.Interfaces;
using CarsMarket.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CarsMarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandsController : ControllerBase
{
    private readonly IBrandRepository _repo;

    public BrandsController(IBrandRepository repo)
    {
        _repo = repo;
    }

    // 1. رابط لجلب كل الماركات
    // GET: api/brands
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var brands = await _repo.GetAllAsync();
        return Ok(brands);
    }

    // 2. رابط لإضافة ماركة جديدة
    // POST: api/brands
    [HttpPost]
    public async Task<IActionResult> Create(Brand brand)
    {
        await _repo.AddAsync(brand);
        await _repo.SaveChangesAsync();
        return Ok(brand);
    }
}