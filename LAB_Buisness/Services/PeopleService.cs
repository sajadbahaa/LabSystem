using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LAB_Buisness.Exceptions.CustomExceptions;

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

        public async Task<IEnumerable<FindPeopleDto>> GetAllAsync()
        {
            var peopleList = await _unitOfWork.People
                .GetAllAsQueryable(asNoTracking: true)
                .ToListAsync();

            return _mapper.Map<List<FindPeopleDto>>(peopleList);
        }


        public async Task<FindPeopleDto?> GetByIdAsync(int id)
        {
            var person = await _unitOfWork.People.GetByIdAsync(id);

            return person==null?null: _mapper.Map<FindPeopleDto>(person);     
        }

        public async Task<int> AddOneAsync(AddPeopleDto dto)
        {
            var Person = _mapper.Map<People>(dto);
            await _unitOfWork.People.AddAsync(Person);
            await _unitOfWork.CommitAsync();
            return Person.PersonID;
        }

        public async Task<bool> UpdateAsync(UpdatePeopleDto dto,int id)
        {
            var existingPerson = await _unitOfWork.People.GetByIdAsync(id);
            if (existingPerson == null)
                return false;
            
            _mapper.Map(dto, existingPerson);

            int result = await _unitOfWork.CommitAsync();

            return result > 0;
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
