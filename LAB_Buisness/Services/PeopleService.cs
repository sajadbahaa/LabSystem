using AutoMapper;
using LAB_Buisness.DTOs.People;
using LAB_Buisness.Interfaces;

namespace LAB_Buisness.Services
{
    public class PeopleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public PeopleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PeopleFindDto>> GetAllAsync()
        {
            var people = await _unitOfWork.People.GetAllAsync();
            return _mapper.Map<IEnumerable<PeopleFindDto>>(people);
        }
    }
}
