using System.Collections.Immutable;
using CryptoExchange.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CryptoExchange.Data.Configurations;
public class AuthUserConfiguration : IEntityTypeConfiguration<AuthUser>
{
    public void Configure(EntityTypeBuilder<AuthUser> builder)
    {
        builder.HasKey(u => u.Id);
        builder.OwnsOne(u => u.Login, login => 
        {
            login.Property(l => l.Value).HasColumnName("Login");
            login.HasIndex(l => l.Value).IsUnique();
        });
        builder.Ignore(u => u.LoginValue);

        builder.Property(a => a.UserId).IsRequired();

        builder.HasOne(a => a.User).WithOne(u => u.AuthUser).HasForeignKey<AuthUser>(a => a.UserId);
    }
}