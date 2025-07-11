using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Services
{
    public class PatientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync()
        {
            var paientList = await _unitOfWork.Patients.FindAllAsync(x => true, includes: ["Persons", "BloodTypes"]);
            return _mapper.Map<IEnumerable<PatientDto>>(paientList);
        }

        public async Task<PatientDto?> GetByIdAsync(int Id)
        {
            var patient = await _unitOfWork.Patients.
                FindAsync(x => x.PatientID == Id, includes: ["Persons", "BloodTypes"], true);
            if (patient == null)
                return null;
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<int> AddOneAsync(PatientDto dto)
        {
            var people = _mapper.Map<Peoples>(dto);
            await _unitOfWork.People.AddAsync(people);
            await _unitOfWork.CommitAsync();

            var patient = _mapper.Map<Patients>(dto);

            var bloodType = await _unitOfWork.BloodTypes.FindAsync(
                                                x => x.BloodTypeName == dto.BloodTypeName);
            if (bloodType != null)
            {
                patient.BloodTypeID = bloodType.BloodTypeID;
            }

            patient.PersonID = people.PersonID; 
            await _unitOfWork.Patients.AddAsync(patient);
            await _unitOfWork.CommitAsync();

            return patient.PatientID;
        }


    }
}
