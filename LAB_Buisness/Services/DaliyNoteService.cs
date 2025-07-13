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
        public async Task<IEnumerable<DaliyNoteDto>> GetAllAsync()
        {
            var qu = _unitOfWork.DaliyNotes.GetAllAsQueryable();
            return await qu
                .ProjectTo<DaliyNoteDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
        public async Task<DaliyNoteDto?> GetByIdAsync(int id)
        {
            var qu = _unitOfWork.DaliyNotes.GetAllAsQueryable();
            return await qu
                .Where(x => x.DaliyNoteID == id)
                .ProjectTo<DaliyNoteDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }
        public async Task<int> AddOneAsync(DaliyNoteDto dto)
        {
            var daliyNote = _mapper.Map<DaliyNotes>(dto);
            await _unitOfWork.DaliyNotes.AddAsync(daliyNote);
            await _unitOfWork.CommitAsync();
            return daliyNote.DaliyNoteID;
        }

        public async Task<bool> UpdateAsync(DaliyNoteDto dto)
        {
            var existingDaliyNote = await _unitOfWork.DaliyNotes
                .FindAsync(d => d.DaliyNoteID == dto.DaliyNoteID);

            if (existingDaliyNote == null)
                return false;

            _mapper.Map(dto, existingDaliyNote);

           await _unitOfWork.DaliyNotes.UpdateAsync(existingDaliyNote);
            await _unitOfWork.CommitAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var existingDaliyNote = await _unitOfWork.DaliyNotes
                .FindAsync(d => d.DaliyNoteID == id);

            if (existingDaliyNote == null)
                return false;

            await _unitOfWork.DaliyNotes.DeleteAsync(existingDaliyNote.DaliyNoteID);
            await _unitOfWork.CommitAsync();

            return true;
        }
    }

}
