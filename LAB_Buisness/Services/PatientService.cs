using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;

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
            var people = await _unitOfWork.Patients.GetAllAsync(true);
            var peopledto = _mapper.Map<IEnumerable<PatientDto>>(people);
            return  peopledto;
        }

        public async Task<PatientDto?> GetByIdAsync(int Id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(Id);
            if (patient == null)
                return null;
            return _mapper.Map<PatientDto>(patient);
        }
    }
}
