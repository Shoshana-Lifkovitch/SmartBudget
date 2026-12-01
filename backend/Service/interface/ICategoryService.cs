using Repository.Entities;
using Service.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interface
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAll();
        CategoryDto GetById(int id);

        List<CategoryDto> GetByUserId(int id);

        CategoryDto Add(CategoryDto dto);
        CategoryDto Update(int id, CategoryDto d);
        void Delete(int id);
        Task<int?> PredictCategoryAsync(string vendorName, List<Category> categories);
    }
}
