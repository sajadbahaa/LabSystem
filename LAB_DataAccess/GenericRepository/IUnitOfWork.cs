using LAB_DataAccess.Entities;
using LAB_DataAccess.GenericRepository;
using Microsoft.EntityFrameworkCore;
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
        IGenericRepository<ActivityLogs, int> ActivityLogs { get; }
        IGenericRepository<AnalycesPatients, int> AnalycesPatients { get; }
        IGenericRepository<Appointments, int> Appointments { get; }
        IGenericRepository<DailyNotes, int> DaliyNotes { get;}
        IGenericRepository<Categories, short> Categories { get; }
        IGenericRepository<DeviceAndAnalysisRelations, short> DeviceAndAnalysisRelations { get; }
        IGenericRepository<Devices, short> Devices { get; }
        IGenericRepository<Doctors, short> Doctors { get; }
        IGenericRepository<People,int>People { get; }
        IGenericRepository<Orders, int> OrdersAnalacyces { get; }
        IGenericRepository<Patients, int> Patients { get; }
        IGenericRepository<Results, int> Results { get; }
        IGenericRepository<Senders, int> Senders { get; }
        IGenericRepository<SubOrderAnalycesPatients, int> SubOrderAnalycesPatients { get; }
        IGenericRepository<SubOrdesrAnalycesResults, int> SubOrdesrAnalycesResults { get; }
        IGenericRepository<Speciliazees, short> Specilaze { get;  }

        /// <summary>
        /// Save all changes as a single transaction.
        /// </summary>
        Task<int> CommitAsync();
        Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters);
        
    }
}
