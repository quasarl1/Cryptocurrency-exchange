using System.Collections.Immutable;
using CryptoExchange.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CryptoExchange.Data.Configurations;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        //general Key
        builder.HasKey(u => u.Id);
        
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        // Unique Tag/Email for removing coincidences
        //Tag can be changed once every 3 weeks
        // builder.HasIndex(u => u.Email).IsUnique();  

        builder.HasOne<User>().WithOne().HasForeignKey<AuthUser>
        (
            a => a.UserId
        );
        builder.OwnsOne(u => u.Tag, tag =>
        {
            tag.Property(t => t.Value).HasColumnName("UserTag");
        });
            builder.OwnsOne(u => u.PublicName, name =>
        {
            name.Property(n => n.Value).HasColumnName("PublicName");
        });
        

        /* builder.OwnsOne(u => u.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("Email");
        });
        */
    }
}