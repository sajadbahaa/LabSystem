using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public  class PeopleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PeopleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PeopleDto>> GetAllAsync()
        {
            var peopleList = await _unitOfWork.People
                .GetAllAsQueryable(true)
                .ToListAsync();
            return _mapper.Map<IEnumerable<PeopleDto>>(peopleList);
        }

        public async Task<PeopleDto?> GetByIdAsync(int id)
        {
            var person = await _unitOfWork.People.GetByIdAsync(id);

            return person==null?null: _mapper.Map<PeopleDto>(person);     
        }

        public async Task<int> AddOneAsync(PeopleDto dto)
        {
            var Person = _mapper.Map<People>(dto);
            await _unitOfWork.People.AddAsync(Person);
            await _unitOfWork.CommitAsync();
            return Person.PersonID;
        }

        public async Task<bool> UpdateAsync(PeopleDto dto)
        {
            var existingPerson = await _unitOfWork.People.GetByIdAsync(dto.PersonID);
            if (existingPerson == null)
                return false;
            
            _mapper.Map(dto, existingPerson);

            return await _unitOfWork.CommitAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

              await _unitOfWork.People.DeleteAsync(id);
            return (await _unitOfWork.CommitAsync())>0;
        }

    }
}
