using System.Collections.Concurrent;
using HospitalManagement.Core.Entities;
using HospitalManagement.Core.Interfaces;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace HospitalManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly HospitalDbContext _db;
    private IDbContextTransaction? _transaction;
    private readonly ConcurrentDictionary<Type, object> _repos = new();

    public IPatientRepository Patients { get; }
    public IDoctorRepository Doctors { get; }
    public IAppointmentRepository Appointments { get; }
    public IMedicalRecordRepository MedicalRecords { get; }

    public UnitOfWork(
        HospitalDbContext db,
        IPatientRepository patients,
        IDoctorRepository doctors,
        IAppointmentRepository appointments,
        IMedicalRecordRepository medicalRecords)
    {
        _db = db;
        Patients = patients;
        Doctors = doctors;
        Appointments = appointments;
        MedicalRecords = medicalRecords;
    }

    public IRepository<T> Repository<T>() where T : BaseEntity =>
        (IRepository<T>)_repos.GetOrAdd(typeof(T), _ => new Repository<T>(_db));

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        await _db.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) =>
        _transaction = await _db.Database.BeginTransactionAsync(ct);

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _db.Dispose();
    }
}