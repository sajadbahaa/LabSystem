//using AutoMapper;
//using LAB_Buisness.DTOs;
//using LAB_Buisness.Interfaces;
//using LAB_DataAccess.Entities;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace LAB_Buisness.Services
//{
//    public  class ResultsService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;


//        public ResultsService(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
//            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
//        }

//        public async Task<IEnumerable<ResultsDtos>> GetAllAsync()
//        {

//            var resultEntities = await _unitOfWork.Results.GetAllAsync();

//            // تحويل الكيانات إلى DTOs باستخدام AutoMapper
//            var ResultsDtos = _mapper.Map<IEnumerable<ResultsDtos>>(resultEntities);
//            return ResultsDtos;
//        }

//        public async Task<ResultsDtos?> GetByIdAsync(int id)
//        {
//            var resultEntity = await _unitOfWork.Results.GetByIdAsync(id);
//            if (resultEntity == null)
//                return null;

//            return _mapper.Map<ResultsDtos>(resultEntity);
//        }

//        public async Task<int> AddAsync(ResultsDtos dto)
//        {
//            // تحويل DTO إلى كيان
//            var entity = _mapper.Map<Results>(dto);

//            await _unitOfWork.Results.AddAsync(entity);
//            await _unitOfWork.CommitAsync();

//            return entity.ResultID;
//        }

//        public async Task<bool> UpdateAsync(ResultsDtos dto)
//        {
//            var existingEntity = await _unitOfWork.Results.GetByIdAsync(dto.ResultID);
//            if (existingEntity == null)
//                return false;

//            // تحديث الحقول من dto إلى الكيان الموجود
//            _mapper.Map(dto, existingEntity);

//            await _unitOfWork.Results.UpdateAsync(existingEntity);
//            await _unitOfWork.CommitAsync();

//            return true;
//        }

       
//        public async Task<bool> DeleteAsync(int id)
//        {
//            if (id <= 0)
//                return false;

//            var existingResult = await _unitOfWork.Results.GetByIdAsync(id);
//            if (existingResult == null)
//                return false;


//            await _unitOfWork.Results.DeleteAsync(id);
//            await _unitOfWork.CommitAsync();

//            return true;
//        }

//    }
//}
