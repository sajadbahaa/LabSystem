
//using AutoMapper;
//using AutoMapper.QueryableExtensions;
//using LAB_Buisness.DTOs;
//using LAB_Buisness.Interfaces;
//using LAB_DataAccess.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace LAB_Buisness.Services
//{
//    public class AppointmentService
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IMapper _mapper;
//        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper)
//        {
//            _unitOfWork = unitOfWork;
//            _mapper = mapper;
//        }

//        public async Task<IEnumerable<FindAppointmentDto>> GetAllAsync()
//        {
//            var query = _unitOfWork.Appointments.GetAllAsQueryable(true);
//            return await query.ProjectTo<FindAppointmentDto>(_mapper.ConfigurationProvider)
//                        .ToListAsync();
//        }

//        public async Task<FindAppointmentDto?> GetByIdAsync(int id)
//        {
//            var appointment = _unitOfWork.Appointments.GetAllAsQueryable(true);
//            return await appointment.Where(x => x.AppoitmentID == id)
//                .ProjectTo<FindAppointmentDto>(_mapper.ConfigurationProvider)
//                .FirstOrDefaultAsync();
//        }

//        public async Task<int> AddAsync(AddAppointmentDto appointmentDto)
//        {
//            var appointment = _mapper.Map<Appointments>(appointmentDto);
//            await _unitOfWork.Appointments.AddAsync(appointment);
//            await _unitOfWork.CommitAsync();
//            return appointment.AppoitmentID;
//        }

//        public async Task<bool> UpdateAsync(UpdateAppointmentDto dto,int AppointmentID )
//        {
//            var existAppointment = await _unitOfWork.Appointments.FindAsync(i => i.AppoitmentID == AppointmentID);
//            if (existAppointment == null)
//                return false;
//            _mapper.Map(dto, existAppointment);
            
//            await _unitOfWork.Appointments.UpdateAsync(existAppointment);
//            int result = await _unitOfWork.CommitAsync();
//            return result > 0;
//        }

//        public async Task<bool> DeleteAsync(int id)
//        {
//            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
//            if (appointment == null)
//            {
//                return false;
//            }
//            await _unitOfWork.Appointments.DeleteAsync(appointment.AppoitmentID);
//             await _unitOfWork.CommitAsync();

//            return true;
//        }
//    }
//}
