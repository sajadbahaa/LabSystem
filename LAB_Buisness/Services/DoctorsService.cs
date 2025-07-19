using AutoMapper;
using AutoMapper.QueryableExtensions;
using LAB_Buisness.DTOs;
using LAB_Buisness.Interfaces;
using LAB_DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using static LAB_Buisness.Exceptions.CustomExceptions;

namespace LAB_Buisness.Services
{
    public class DoctorsService
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DoctorsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FindDoctorsDto>> GetAllAsync()
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable().Include(x=>x.Person).Include(x=>x.speciliaze)
                .ProjectTo<FindDoctorsDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<FindDoctorsDto?> GetByIdAsync(int Id)
        {
            return await _unitOfWork.Doctors.GetAllAsQueryable(true).Include(x=>x.Person).Include(x => x.speciliaze).Where(x => x.DoctorID == Id)
                                .ProjectTo<FindDoctorsDto>(_mapper.ConfigurationProvider)
                                .FirstOrDefaultAsync();
        }

        public async Task<short> AddOneAsync(AddDoctorsDto dto)
        {

            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                // أضف كائن People يدويًا
                
                var doctor = _mapper.Map<Doctors>(dto);


                await _unitOfWork.People.AddAsync(doctor.Person);
                var result = await _unitOfWork.CommitAsync();

                if (result == 0)
                {
                    await transaction.RollbackAsync();
                    return 0;
                }

                doctor.PersonID = doctor.Person.PersonID;
                
                await _unitOfWork.Doctors.AddAsync(doctor);
                result = await _unitOfWork.CommitAsync();

                if (result == 0)
                {
                    await transaction.RollbackAsync();
                    return 0;
                }

                await transaction.CommitAsync();
                return doctor.DoctorID;
            }
            catch(Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                return 0;
            }

        }

        //public async Task<FindDoctorsDto?> GetByNameAsync(string name)
        //{
        //    return await _unitOfWork.Doctors.GetAllAsQueryable()
        //        .Where(d => d.Name == name)
        //        .ProjectTo<FindDoctorsDto>(_mapper.ConfigurationProvider)
        //        .FirstOrDefaultAsync();
        //}

        public async Task<bool> UpdateAsync(UpdateDoctorsDto dto, short id)
        {
            await using var transaction = await _unitOfWork.BeginTransactionAsync();
            try
            {
                var existingDoctor = await _unitOfWork.Doctors.GetAllAsQueryable(true)
                    .Include(x => x.Person)
                    .Include(x => x.speciliaze)
                    .Where(x => x.DoctorID == id)
                    .FirstOrDefaultAsync();

                if (existingDoctor == null) return false;

                if (existingDoctor.Person.Name != dto.Name)
                {
                    await _unitOfWork.People.UpdateAsync(existingDoctor.Person);
                    

                    if (await _unitOfWork.CommitAsync()==0)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    };

                }

                // ✅ Map other properties
                _mapper.Map(dto, existingDoctor);


                // ✅ Save changes
                await _unitOfWork.Doctors.UpdateAsync(existingDoctor);
                 await _unitOfWork.CommitAsync();
                await transaction.CommitAsync();

                return   true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        //public  async Task<short?> GetOrCreateSenderIdAsync( string? senderName)
        //{
        //    if (string.IsNullOrWhiteSpace(senderName))
        //        return null;

        //    var existingId = await _unitOfWork.Senders.GetAllAsQueryable()
        //        .Where(s => s.Name == senderName)
        //        .Select(s => (short?)s.SenderID)
        //        .FirstOrDefaultAsync();

        //    if (existingId != null)
        //        return existingId;

        //    var newSender = new Senders { Name = senderName };
        //    await _unitOfWork.Senders.AddAsync(newSender);
        //    await _unitOfWork.CommitAsync();
        //    return newSender.SenderID;
        //}
        public async Task<bool> DeleteAsync(short id)
        {
            
           await using var transaction =  await _unitOfWork.BeginTransactionAsync();
            try
            {
                if (id <= 0) return false;

                int personID = await _unitOfWork.Doctors
                    .GetAllAsQueryable(true)
                    .Where(x => x.DoctorID == id)
                    .Select(x => x.PersonID)
                    .FirstOrDefaultAsync();


                if (personID == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }


                await _unitOfWork.Doctors.DeleteAsync(id);
                await _unitOfWork.CommitAsync();

                await _unitOfWork.People.DeleteAsync(personID);
                await _unitOfWork.CommitAsync();


                await transaction.CommitAsync();
                return true;

            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }
    }
}