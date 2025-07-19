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
       
        IGenericRepository<Analyces, int> Analyces { get; }
        IGenericRepository<AnalycesPatients, int> AnalycesPatients { get; }
        IGenericRepository<Appointments, int> Appointments { get; }
        IGenericRepository<DaliyNotes, int> DaliyNotes { get;}
        IGenericRepository<Categories, short> Categories { get; }
        IGenericRepository<DeviceAndAnalysisRelations, ushort> DeviceAndAnalysisRelations { get; }
        IGenericRepository<Devices, ushort> Devices { get; }
        IGenericRepository<Doctors, short> Doctors { get; }
        IGenericRepository<People,int>People { get; }
        IGenericRepository<OrdersAnalacyces, int> OrdersAnalacyces { get; }
        IGenericRepository<Patients, int> Patients { get; }
        IGenericRepository<Results, int> Results { get; }
        IGenericRepository<Senders, short> Senders { get; }
        IGenericRepository<SubOrderAnalycesPatients, int> SubOrderAnalycesPatients { get; }
        IGenericRepository<SubOrdesrAnalycesResults, int> SubOrdesrAnalycesResults { get; }
        IGenericRepository<Speciliazees, short> Specilaze { get;  }


        /// <summary>
        /// Save all changes as a single transaction.
        /// </summary>
        Task<int> CommitAsync();
    }
}
