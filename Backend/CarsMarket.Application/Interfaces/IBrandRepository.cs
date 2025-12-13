using CarsMarket.Domain.Entities; // تأكد أن هذا المسار يطابق مكان الـ Entities عندك

namespace CarsMarket.Application.Interfaces;

public interface IBrandRepository
{
    // دالة لجلب كل الماركات
    Task<IEnumerable<Brand>> GetAllAsync();
    
    // دالة لجلب ماركة واحدة بالمعرف
    Task<Brand?> GetByIdAsync(int id);
    
    // دالة لإضافة ماركة جديدة
    Task AddAsync(Brand brand);
    
    // دالة لحفظ التغييرات
    Task SaveChangesAsync();
}