using LAB_DataAccess.Entities;
using LAB_DataAccess.GenericRepository;
using Microsoft.EntityFrameworkCore.Storage;

namespace LAB_Buisness.Interfaces
{
    /// <summary>
    /// Unit of Work to handle transactions.
    /// </summary>
    public interface IUnitOfWork :  IAsyncDisposable
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
        IGenericRepository<Peoples, int> People { get; }
        IGenericRepository<Analyces, int> Analyces { get; }
        IGenericRepository<AnalycesPatients, int> AnalycesPatients { get; }
        IGenericRepository<Appointments, int> Appointments { get; }
        IGenericRepository<BloodTypes, byte> BloodTypes { get; }
        IGenericRepository<DaliyNotes, int> DaliyNotes { get;}
        IGenericRepository<Categories, ushort> Categories { get; }
        IGenericRepository<DeviceAndAnalysisRelations, ushort> DeviceAndAnalysisRelations { get; }
        IGenericRepository<Devices, ushort> Devices { get; }
        IGenericRepository<Doctors, short> Doctors { get; }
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
