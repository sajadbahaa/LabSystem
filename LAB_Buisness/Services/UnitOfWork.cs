using LAB_Buisness.Interfaces;
using LAB_DataAccess.Data;
using LAB_DataAccess.Entities;
using LAB_DataAccess.GenericRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LAB_Buisness.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        
        private IGenericRepository<Analyces, int>? _analyces;
        private IGenericRepository<AnalycesPatients, int>? _analycesPatients;
        private IGenericRepository<Appointments, int>? _appointments;
        private IGenericRepository<DailyNotes, int>? _daliyNotes;
        private IGenericRepository<Categories, short>? _departmentAnalayses;
        private IGenericRepository<DeviceAndAnalysisRelations, short>? _deviceAndAnalysisRelations;
        private IGenericRepository<Devices, short>? _devices;
        private IGenericRepository<Doctors, short>? _doctors;
        private IGenericRepository<Orders, int>? _ordersAnalacyces;
        private IGenericRepository<Patients, int>? _patients;
        private IGenericRepository<Results, int>? _results;
        private IGenericRepository<Senders, int>? _senders;
        private IGenericRepository<SubOrderAnalycesPatients, int>? _subOrderAnalycesPatients;
        private IGenericRepository<SubOrdesrAnalycesResults, int>? _subOrdesrAnalycesResults;
        private IGenericRepository<People, int>? _People;
        private IGenericRepository<Speciliazees, short>? _specilzes;
        private IGenericRepository<ActivityLogs, int>? _ActivityLogs;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }
        public IGenericRepository<ActivityLogs, int> ActivityLogs =>
            _ActivityLogs ??= new GenericRepository<ActivityLogs,int>(_context);

        public IGenericRepository<AnalycesPatients, int> AnalycesPatients =>
            _analycesPatients ??= new GenericRepository<AnalycesPatients, int>(_context);

        public IGenericRepository<Appointments, int> Appointments =>
            _appointments ??= new GenericRepository<Appointments, int>(_context);

      
        public IGenericRepository<DailyNotes, int> DaliyNotes =>
            _daliyNotes ??= new GenericRepository<DailyNotes, int>(_context);

        public IGenericRepository<Categories, short> Categories =>
            _departmentAnalayses ??= new GenericRepository<Categories, short>(_context);

        public IGenericRepository<DeviceAndAnalysisRelations, short> DeviceAndAnalysisRelations =>
            _deviceAndAnalysisRelations ??= new GenericRepository<DeviceAndAnalysisRelations, short>(_context);

        public IGenericRepository<Devices, short> Devices =>
            _devices ??= new GenericRepository<Devices, short>(_context);

        public IGenericRepository<Doctors, short> Doctors =>
            _doctors ??= new GenericRepository<Doctors, short>(_context);

        public IGenericRepository<Orders, int> OrdersAnalacyces =>
            _ordersAnalacyces ??= new GenericRepository<Orders, int>(_context);

        public IGenericRepository<Patients, int> Patients =>
            _patients ??= new GenericRepository<Patients, int>(_context);

        public IGenericRepository<Results, int> Results =>
            _results ??= new GenericRepository<Results, int>(_context);

        public IGenericRepository<Senders, int> Senders =>
            _senders ??= new GenericRepository<Senders, int>(_context);

        public IGenericRepository<SubOrderAnalycesPatients, int> SubOrderAnalycesPatients =>
            _subOrderAnalycesPatients ??= new GenericRepository<SubOrderAnalycesPatients, int>(_context);

        public IGenericRepository<SubOrdesrAnalycesResults, int> SubOrdesrAnalycesResults =>
            _subOrdesrAnalycesResults ??= new GenericRepository<SubOrdesrAnalycesResults, int>(_context);

        public IGenericRepository<Analyces, int> Analyces =>
           _analyces ??= new GenericRepository<Analyces, int>(_context);

        public IGenericRepository<People, int> People => 
            _People??=new GenericRepository<People, int>(_context);

        public IGenericRepository<Speciliazees, short> Specilaze => 
            _specilzes??=new GenericRepository<Speciliazees,short>(_context);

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

        public async Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters)
        {
            return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
        }
    }
}