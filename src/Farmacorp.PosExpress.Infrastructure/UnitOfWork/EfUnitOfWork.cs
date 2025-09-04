using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farmacorp.PosExpress.Application.Abstractions;
using Farmacorp.PosExpress.Infrastructure.Persistence;

namespace Farmacorp.PosExpress.Infrastructure.UnitOfWork
{
    public class EfUnitOfWork : IUnitOfWork
    {

        private readonly PosExpressDbContext _db;

        public EfUnitOfWork(PosExpressDbContext db) => _db = db;
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
    }
}