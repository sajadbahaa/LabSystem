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

    public async Task<IEnumerable<AnalycesQuery>> GetAllAsync(short NumPage = 1)
    {
        return await _unitOfWork.Analyces
        .GetAllAsQueryable(true).Skip((NumPage - 1) * 20).Take(20)
        .ProjectTo<AnalycesQuery>(_mapper.ConfigurationProvider)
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
        await using var transaction = await _unitOfWork.BeginTransactionAsync();

        try
        {
            var existingAnalyze = await _unitOfWork.Analyces
                .GetAllAsQueryable(asNoTracking: true)
                .FirstOrDefaultAsync(a => a.AnylysisName!.ToLower()! == dto.AnylysisName!.ToLower());

            int analysisId;

            if (existingAnalyze != null)
            {
                analysisId = existingAnalyze.AnalyssisID;

                var existingDeviceIds = await _unitOfWork.DeviceAndAnalysisRelations
                    .GetAllAsQueryable(asNoTracking: true)
                    .Where(r => r.AnalysisID == analysisId)
                    .Select(r => r.DeviceID)
                    .ToListAsync();

                var newDeviceRelations = dto.DeviceID
                    .Except(existingDeviceIds)
                    .Select(deviceId => new DeviceAndAnalysisRelations
                    {
                        DeviceID = deviceId,
                        AnalysisID = analysisId
                    })
                    .ToList();

                if (newDeviceRelations.Any())
                    await _unitOfWork.DeviceAndAnalysisRelations.AddRangeAsync(newDeviceRelations);
            }
            else
            {
                // إضافة تحليل جديد
                var analyze = _mapper.Map<Analyces>(dto);
                await _unitOfWork.Analyces.AddAsync(analyze);
                await _unitOfWork.CommitAsync();

                analysisId = analyze.AnalyssisID;

                var newDeviceRelations = dto.DeviceID
                    .Select(deviceId => new DeviceAndAnalysisRelations
                    {
                        DeviceID = deviceId,
                        AnalysisID = analysisId
                    })
                    .ToList();

                if (newDeviceRelations.Any())
                    await _unitOfWork.DeviceAndAnalysisRelations.AddRangeAsync(newDeviceRelations);
            }

            await _unitOfWork.CommitAsync();
            await transaction.CommitAsync();

            return analysisId;
        }
        catch
        {
            await transaction.RollbackAsync();
            return null;
        }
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
