using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services;

public class ActivityLogService(IMapper _mapper, IUnitOfWork _unitOfWork)
{
    public async Task<IEnumerable<ActivityLogsDto>> GetAllAsync(short NumPage = 1)
    {
        return await _unitOfWork.ActivityLogs.GetAllAsQueryable(true).Skip((NumPage - 1) * 20).Take(20)
            .ProjectTo<ActivityLogsDto>(_mapper.ConfigurationProvider).ToListAsync();
    }

    public async Task<ActivityLogsDto?> GetByIdAsync(int id)
    {
        return await _unitOfWork.ActivityLogs.GetAllAsQueryable(true)
             .Where(x => x.AuditLogID == id)
             .ProjectTo<ActivityLogsDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync();
    }

    public async Task<int> AddAsync(ActivityLogsDto activityLogDto)
    {
        var activityLog = _mapper.Map<ActivityLogs>(activityLogDto);
        await _unitOfWork.ActivityLogs.AddAsync(activityLog);
        await _unitOfWork.CommitAsync();
        return activityLog.AuditLogID;
    }

    public async Task<bool> UpdateAsync(ActivityLogsDto activityLogDto)
    {
        var activityLog = await _unitOfWork.ActivityLogs.GetByIdAsync(activityLogDto.AuditLogID);
        if (activityLog == null)
            return false;
        
        _mapper.Map(activityLogDto, activityLog);
        await _unitOfWork.ActivityLogs.UpdateAsync(activityLog);
        return await _unitOfWork.CommitAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var activityLog = await _unitOfWork.ActivityLogs.GetByIdAsync(id);
        if (activityLog == null)
            return false;
        await _unitOfWork.ActivityLogs.DeleteAsync(activityLog.AuditLogID);
        return await _unitOfWork.CommitAsync() > 0;
    }

    public async Task<IEnumerable<ActivityLogsDto>> GetByUserNameAsync(string userName)
    {
        return await _unitOfWork.ActivityLogs.GetAllAsQueryable(true)
            .Where(x => x.UserName == userName)
            .ProjectTo<ActivityLogsDto>(_mapper.ConfigurationProvider).ToListAsync();
    }

    public async Task<IEnumerable<ActivityLogsDto>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _unitOfWork.ActivityLogs.GetAllAsQueryable(true)
            .Where(x => x.EventDate >= startDate && x.EventDate <= endDate)
            .ProjectTo<ActivityLogsDto>(_mapper.ConfigurationProvider).ToListAsync();
    }

    public async Task<IEnumerable<ActivityLogsDto>> GetByDeviceAsync(string device)
    {
        return await _unitOfWork.ActivityLogs.GetAllAsQueryable(true)
            .Where(x => x.DeviceInfo == device)
            .ProjectTo<ActivityLogsDto>(_mapper.ConfigurationProvider).ToListAsync();
    }
}