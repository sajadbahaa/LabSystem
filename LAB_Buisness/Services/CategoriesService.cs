using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services;

public class CategoriesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoriesService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<IEnumerable<CategoriesDtos>> GetAllAsync(short NumPage = 1)
    {
       return await _unitOfWork.Categories.GetAllAsQueryable(true)
            .Skip((NumPage - 1) * 20)
            .Take(20)
            .ProjectTo<CategoriesDtos>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CategoriesDtos?> GetByIdAsync(short id)
    {
        var CategoryEntity = await _unitOfWork.Categories.GetByIdAsync(id);
        return CategoryEntity==null?null: _mapper.Map<CategoriesDtos>(CategoryEntity);
    }

    public async Task<short?> AddAsync(CategoriesDtos dto)
    {
        var entity = _mapper.Map<Categories>(dto);

        await _unitOfWork.Categories.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        return entity.CategoryID;
    }

    public async Task<bool> UpdateAsync(CategoriesDtos dto)
    {
        var existingEntity = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryID);

        if (existingEntity == null) return false;
        _mapper.Map(dto, existingEntity);
        return await _unitOfWork.CommitAsync() > 0;
    }

    public async Task<bool> DeleteAsync(short id)
    {
        if (id <= 0)
            return false;

         await _unitOfWork.Categories.DeleteAsync(id);
        return await _unitOfWork.CommitAsync()>0;
    }

    public async Task<bool> ExistAsync(string name)
    {
        var o = await _unitOfWork.Categories.FindAsync(c => c.CategoryName == name);
        return o != null;
    }
}
