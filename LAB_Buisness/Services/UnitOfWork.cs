using LAB_Buisness.Interfaces;
using LAB_DataAccess.Data;
using LAB_DataAccess.Entities;
using LAB_DataAccess.GenericRepository;
using Microsoft.EntityFrameworkCore.Storage;

namespace LAB_Buisness.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IGenericRepository<Peoples, int>? _people;
        private IGenericRepository<Analyces, int>? _analyces;
        private IGenericRepository<AnalycesPatients, int>? _analycesPatients;
        private IGenericRepository<Appointments, int>? _appointments;
        private IGenericRepository<BloodTypes, byte>? _bloodTypes;
        private IGenericRepository<DaliyNotes, int>? _daliyNotes;
        private IGenericRepository<Categories, ushort>? _departmentAnalayses;
        private IGenericRepository<DeviceAndAnalysisRelations, ushort>? _deviceAndAnalysisRelations;
        private IGenericRepository<Devices, ushort>? _devices;
        private IGenericRepository<Doctors, short>? _doctors;
        private IGenericRepository<OrdersAnalacyces, int>? _ordersAnalacyces;
        private IGenericRepository<Patients, int>? _patients;
        private IGenericRepository<Results, int>? _results;
        private IGenericRepository<Senders, ushort>? _senders;
        private IGenericRepository<Speciliazees, ushort>? _speciliazees;
        private IGenericRepository<SubOrderAnalycesPatients, int>? _subOrderAnalycesPatients;
        private IGenericRepository<SubOrdesrAnalycesResults, int>? _subOrdesrAnalycesResults;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Peoples, int> People =>
            _people ??= new GenericRepository<Peoples, int>(_context);

        public IGenericRepository<AnalycesPatients, int> AnalycesPatients =>
            _analycesPatients ??= new GenericRepository<AnalycesPatients, int>(_context);

        public IGenericRepository<Appointments, int> Appointments =>
            _appointments ??= new GenericRepository<Appointments, int>(_context);

        public IGenericRepository<BloodTypes, byte> BloodTypes =>
            _bloodTypes ??= new GenericRepository<BloodTypes, byte>(_context);

        public IGenericRepository<DaliyNotes, int> DaliyNotes =>
            _daliyNotes ??= new GenericRepository<DaliyNotes, int>(_context);

        public IGenericRepository<Categories, ushort> Categories =>
            _departmentAnalayses ??= new GenericRepository<Categories, ushort>(_context);

        public IGenericRepository<DeviceAndAnalysisRelations, ushort> DeviceAndAnalysisRelations =>
            _deviceAndAnalysisRelations ??= new GenericRepository<DeviceAndAnalysisRelations, ushort>(_context);

        public IGenericRepository<Devices, ushort> Devices =>
            _devices ??= new GenericRepository<Devices, ushort>(_context);

        public IGenericRepository<Doctors, short> Doctors =>
            _doctors ??= new GenericRepository<Doctors, short>(_context);

        public IGenericRepository<OrdersAnalacyces, int> OrdersAnalacyces =>
            _ordersAnalacyces ??= new GenericRepository<OrdersAnalacyces, int>(_context);

        public IGenericRepository<Patients, int> Patients =>
            _patients ??= new GenericRepository<Patients, int>(_context);

        public IGenericRepository<Results, int> Results =>
            _results ??= new GenericRepository<Results, int>(_context);

        public IGenericRepository<Senders, ushort> Senders =>
            _senders ??= new GenericRepository<Senders, ushort>(_context);

        public IGenericRepository<Speciliazees, ushort> Speciliazees =>
            _speciliazees ??= new GenericRepository<Speciliazees, ushort>(_context);

        public IGenericRepository<SubOrderAnalycesPatients, int> SubOrderAnalycesPatients =>
            _subOrderAnalycesPatients ??= new GenericRepository<SubOrderAnalycesPatients, int>(_context);

        public IGenericRepository<SubOrdesrAnalycesResults, int> SubOrdesrAnalycesResults =>
            _subOrdesrAnalycesResults ??= new GenericRepository<SubOrdesrAnalycesResults, int>(_context);

        public IGenericRepository<Analyces, int> Analyces =>
           _analyces ??= new GenericRepository<Analyces, int>(_context);

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (_context != null)
            {
                await _context.DisposeAsync();
            }
        }

        public void Dispose()
        {
            _context?.Dispose();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }
    }
}