using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CategoryRepository> _logger;

        public CategoryRepository(AppDbContext context, ILogger<CategoryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Category category)
        {
            _logger.LogInformation("Создание категории: Name={Name}", category.Name);
            _context.Categories.Add(category);
            _context.SaveChanges();
            _logger.LogInformation("Категория создана с Id={Id}", category.Id);
        }

        public IEnumerable<Category> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех категорий");
            // AsNoTracking ускоряет чтение, если не планируем менять объекты сразу
            var list = _context.Categories.AsNoTracking().ToList();
            _logger.LogInformation("Получено {Count} категорий", list.Count);
            return list;
        }

        public Category ReadById(int id)
        {
            _logger.LogInformation("Поиск категории по Id={Id}", id);
            var category = _context.Categories.Find(id);
            if (category == null)
                _logger.LogWarning("Категория с Id={Id} не найдена", id);
            return category;
        }

        public void Update(Category category)
        {
            _logger.LogInformation("Обновление категории Id={Id}", category.Id);
            _context.Categories.Update(category);
            _context.SaveChanges();
            _logger.LogInformation("Категория Id={Id} обновлена", category.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление категории Id={Id}", id);
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
                _logger.LogInformation("Категория Id={Id} удалена", id);
            }
            else
            {
                _logger.LogWarning("Попытка удаления несуществующей категории Id={Id}", id);
            }
        }
    }
}