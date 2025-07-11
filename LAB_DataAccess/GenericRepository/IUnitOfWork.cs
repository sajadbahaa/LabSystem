using LAB_DataAccess.Entities;
using LAB_DataAccess.GenericRepository;

namespace LAB_Buisness.Interfaces
{
    /// <summary>
    /// Unit of Work to handle transactions.
    /// </summary>
    public interface IUnitOfWork :  IAsyncDisposable
    {
        IGenericRepository<Peoples, int> People { get; }
        IGenericRepository<Analyces, int> Analyces { get; }
        IGenericRepository<AnalycesPatients, int> AnalycesPatients { get; }
        IGenericRepository<Appointments, int> Appointments { get; }
        IGenericRepository<BloodTypes, byte> BloodTypes { get; }
        IGenericRepository<DaliyNotes, int> DaliyNotes { get; }
        IGenericRepository<DepartmentAnalayses, ushort> DepartmentAnalayses { get; }
        IGenericRepository<DeviceAndAnalysisRelations, ushort> DeviceAndAnalysisRelations { get; }
        IGenericRepository<Devices, ushort> Devices { get; }
        IGenericRepository<Doctors, ushort> Doctors { get; }
        IGenericRepository<OrdersAnalacyces, int> OrdersAnalacyces { get; }
        IGenericRepository<Patients, int> Patients { get; }
        IGenericRepository<Results, int> Results { get; }
        IGenericRepository<Senders, ushort> Senders { get; }
        IGenericRepository<Speciliazees, ushort> Speciliazees { get; }
        IGenericRepository<SubOrderAnalycesPatients, int> SubOrderAnalycesPatients { get; }
        IGenericRepository<SubOrdesrAnalycesResults, int> SubOrdesrAnalycesResults { get; }
        

        /// <summary>
        /// Save all changes as a single transaction.
        /// </summary>
        Task<int> CommitAsync();
    }
}
