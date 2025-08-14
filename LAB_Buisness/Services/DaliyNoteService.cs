using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class DaliyNoteService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public DaliyNoteService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper ;
        }
        public async Task<IEnumerable<DaliyNoteDto>> GetAllAsync(short NumPage = 1)
        {
            return await _unitOfWork.DaliyNotes.GetAllAsQueryable(true)
                .Skip((NumPage - 1) * 20)
                .Take(20)
                .ProjectTo<DaliyNoteDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        public async Task<DaliyNoteDto?> GetByIdAsync(int id)
        {
            return await _unitOfWork.DaliyNotes.GetAllAsQueryable(true)
                .Where(x => x.DaliyNoteID == id)
                .ProjectTo<DaliyNoteDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
        public async Task<int?> AddOneAsync(DaliyNoteDto dto)
        {
            var daliyNote = _mapper.Map<DailyNotes>(dto);
            await _unitOfWork.DaliyNotes.AddAsync(daliyNote);
            await _unitOfWork.CommitAsync();
            return daliyNote.DaliyNoteID;
        }

        public async Task<bool> UpdateAsync(DaliyNoteDto dto)
        {
          var existingDaliyNote = await _unitOfWork.DaliyNotes.GetByIdAsync(dto.DaliyNoteID);
            if (existingDaliyNote == null)
                return false;

            _mapper.Map(dto, existingDaliyNote);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id<=0)
                return false;

            await _unitOfWork.DaliyNotes.DeleteAsync(id);

            return await _unitOfWork.CommitAsync() > 0;
        }
    }
}
