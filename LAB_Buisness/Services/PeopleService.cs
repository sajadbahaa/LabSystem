using AutoMapper;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;

namespace LAB_Buisness.Services
{
    public class PeopleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;



        public PeopleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<IEnumerable<PeopleDto>> GetAllAsync()
        {
            
            var peopleEntities = await _unitOfWork.People.GetAllAsync();

            // تحويل الكيانات إلى DTOs باستخدام AutoMapper
            var peopleDtos = _mapper.Map<IEnumerable<PeopleDto>>(peopleEntities);

            return peopleDtos;
        }

        // مثال: جلب شخص واحد بواسطة المعرف
        public async Task<PeopleDto?> GetByIdAsync(int id)
        {
            var personEntity = await _unitOfWork.People.GetByIdAsync(id);
            if (personEntity == null)
                return null;

            return _mapper.Map<PeopleDto>(personEntity);
        }

        // إضافة شخص جديد
        public async Task<int> AddAsync(PeopleDto dto)
        {
            // تحويل DTO إلى كيان
            var entity = _mapper.Map<Peoples>(dto);

            await _unitOfWork.People.AddAsync(entity);
            await _unitOfWork.CommitAsync();

            return entity.PersonID;
        }

        // تحديث بيانات شخص
        public async Task<bool> UpdateAsync(PeopleDto dto)
        {
            var existingEntity = await _unitOfWork.People.GetByIdAsync(dto.PersonID);
            if (existingEntity == null)
                return false;

            // تحديث الحقول من dto إلى الكيان الموجود
            _mapper.Map(dto, existingEntity);

            await _unitOfWork.People.UpdateAsync(existingEntity);
            await _unitOfWork.CommitAsync();

            return true;
        }

        // حذف شخص
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
                return false;

            await _unitOfWork.People.DeleteAsync(id);
            await _unitOfWork.CommitAsync();

            return true;
        }
    }

}
