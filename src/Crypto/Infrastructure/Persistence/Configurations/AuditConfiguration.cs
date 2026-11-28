using System.Collections.Immutable;
using CryptoExchange.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CryptoExchange.Data.Configurations;
public class AuditConfiguration : IEntityTypeConfiguration<UserAuditLogs>
{
    public void Configure(EntityTypeBuilder<UserAuditLogs> builder)
    {
        
    builder.HasKey(o => o.Id);

    }
}
