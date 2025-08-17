
using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace LAB_Buisness.Services
{
    public class AppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FindAppointmentsDto>> GetAllAsync(short NumPage =1)
        {
            var query = _unitOfWork.Appointments.GetAllAsQueryable(true).Skip((NumPage - 1) * 20)
                .Take(20);
            return await query.ProjectTo<FindAppointmentsDto>(_mapper.ConfigurationProvider)
                        .ToListAsync();
        }

        public async Task<FindAppointmentsDto?> GetByIdAsync(int id)
        {
            var appointment = _unitOfWork.Appointments.GetAllAsQueryable(true);
            return await appointment.Where(x => x.AppoitmentID == id)
                .ProjectTo<FindAppointmentsDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(AppointmentDto appointmentDto)
        {
            var appointment = _mapper.Map<Appointments>(appointmentDto);
            await _unitOfWork.Appointments.AddAsync(appointment);
            await _unitOfWork.CommitAsync();
            return appointment.AppoitmentID;
        }

        public async Task<bool> UpdateAsync(AppointmentDto dto)
        {
            var existAppointment = await _unitOfWork.Appointments.GetByIdAsync(dto.AppoitmentID);
            if (existAppointment == null)
                return false;
            _mapper.Map(dto, existAppointment);

            await _unitOfWork.Appointments.UpdateAsync(existAppointment);
            int result = await _unitOfWork.CommitAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);
            if (appointment == null)
            {
                return false;
            }
            await _unitOfWork.Appointments.DeleteAsync(appointment.AppoitmentID);
            await _unitOfWork.CommitAsync();

            return true;
        }
    }
}
