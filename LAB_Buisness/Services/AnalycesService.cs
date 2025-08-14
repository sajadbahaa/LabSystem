using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

public class AnalycesService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public AnalycesService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AnalycesDto>> GetAllAsync(short NumPage = 1)
    {
        return await _unitOfWork.Analyces
        .GetAllAsQueryable(true).Skip((NumPage - 1) * 20).Take(20)
        .ProjectTo<AnalycesDto>(_mapper.ConfigurationProvider)
        .ToListAsync();
    }

    public async Task<AnalycesDto?> GetByIdAsync(int id)
    {
        return await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Where(a => a.AnalyssisID == id)
            .ProjectTo<AnalycesDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<int?> AddAsync(AnalycesDto dto)
    {
        var existingAnalyze = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .FirstOrDefaultAsync(a => a.AnylysisName == dto.AnylysisName);

        if (existingAnalyze != null)
        {
            foreach (var deviceId in dto.DeviceID)
            {
                var existsRelation = await _unitOfWork.DeviceAndAnalysisRelations
                    .GetAllAsQueryable(true)
                    .AnyAsync(r => r.DeviceID == deviceId && r.AnalysisID == existingAnalyze.AnalyssisID);

                if (!existsRelation)
                {
                    await _unitOfWork.DeviceAndAnalysisRelations.AddAsync(new DeviceAndAnalysisRelations
                    {
                        DeviceID = deviceId,
                        AnalysisID = existingAnalyze.AnalyssisID
                    });
                }
            }
            await _unitOfWork.CommitAsync();
            return existingAnalyze.AnalyssisID;
        }

        var analyze = _mapper.Map<Analyces>(dto);
        await _unitOfWork.Analyces.AddAsync(analyze);
        await _unitOfWork.CommitAsync();

        foreach (var deviceId in dto.DeviceID)
        {
            await _unitOfWork.DeviceAndAnalysisRelations.AddAsync(new DeviceAndAnalysisRelations
            {
                DeviceID = deviceId,
                AnalysisID = analyze.AnalyssisID
            });
        }
        await _unitOfWork.CommitAsync();

        return analyze.AnalyssisID;
    }

    public async Task<bool> UpdateAsync(AnalycesDto dto)
    {
        var existing = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Include(a => a.DeviceAndAnalysisRelations)
            .FirstOrDefaultAsync(a => a.AnalyssisID == dto.AnalyssisID);

        if (existing == null)
            return false;

        _mapper.Map(dto, existing);
        await _unitOfWork.Analyces.UpdateAsync(existing);

        var oldRelations = existing.DeviceAndAnalysisRelations?.ToList() ?? [];
        foreach (var rel in oldRelations)
            await _unitOfWork.DeviceAndAnalysisRelations.DeleteAsync(rel.ID);

        await _unitOfWork.CommitAsync();

        foreach (var deviceId in dto.DeviceID)
        {
            await _unitOfWork.DeviceAndAnalysisRelations.AddAsync(new DeviceAndAnalysisRelations
            {
                DeviceID = deviceId,
                AnalysisID = dto.AnalyssisID
            });
        }

        return await _unitOfWork.CommitAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var analyze = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Include(a => a.DeviceAndAnalysisRelations)
            .FirstOrDefaultAsync(a => a.AnalyssisID == id);

        if (analyze == null)
            return false;

        // حذف العلاقات في الجدول الوسيط
        var relations = (analyze.DeviceAndAnalysisRelations!.ToList());
        foreach (var rel in relations)
        {
            await _unitOfWork.DeviceAndAnalysisRelations.DeleteAsync(rel.ID);
        }

        // حذف التحليل نفسه
        await _unitOfWork.Analyces.DeleteAsync(id);

        return await _unitOfWork.CommitAsync() > 0;
    }

    public async Task<bool> ExistAsync(string name)
    {
        var exist = await _unitOfWork.Analyces.
            FindAsync(x => x.AnylysisName == name,asNoTracking: true);
        return exist != null;
    }

    public async Task<AnalycesDto?> FindByNameAsync(string name)
    {
        var result = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Include(a => a.DeviceAndAnalysisRelations)
            .Where(a => a.AnylysisName == name)
            .ToListAsync();

        return result
            .Select(a => _mapper.Map<AnalycesDto>(a))
            .FirstOrDefault();
    }

    public async Task<IEnumerable<AnalycesDto>> GetByCategoryAsync(short categoryId)
    {
        var result = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Include(a => a.DeviceAndAnalysisRelations)
            .Where(a => a.CategoryID == categoryId)
            .ToListAsync();

        return result.Select(a => _mapper.Map<AnalycesDto>(a));
    }

    public async Task<IEnumerable<AnalycesDto>> GetByDeviceAsync(short deviceId)
    {
        var result = await _unitOfWork.Analyces
            .GetAllAsQueryable(true)
            .Include(a => a.DeviceAndAnalysisRelations)
            .Where(a => a.DeviceAndAnalysisRelations
            != null && a.DeviceAndAnalysisRelations.Any(d => d.DeviceID == deviceId))
            .ToListAsync();

        return result.Select(a => _mapper.Map<AnalycesDto>(a));
    }
}
