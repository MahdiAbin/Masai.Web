using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistent.Ef.Users
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users","user");

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(x => x.AvatorName)
                .HasMaxLength(30);

            builder.Property(x => x.Password)
                .IsRequired()
                .HasMaxLength(120);


            builder.OwnsOne(x => x.PhoneNumber, options =>
            {
                options.Property(x=>x.Value)
                .HasColumnName("PhoneNumber")
                .IsRequired();
            });

            builder.OwnsMany(x => x.Roles, options =>
            {
                options.ToTable("Roles", "user");
                options.HasIndex(b => b.UserId);
            });

            builder.OwnsMany(x => x.Addresses, option =>
            {
                option.ToTable("Addresses", "user");
                option.HasIndex(b => b.UserId);


                option.Property(b => b.Shire)
                     .IsRequired().HasMaxLength(100);

                option.Property(b => b.City)
                    .IsRequired().HasMaxLength(100);

                option.Property(b => b.FullName)
                   .IsRequired().HasMaxLength(50);

                option.Property(b => b.NationalCode)
                    .IsRequired().HasMaxLength(10);

                option.Property(b => b.PostalCode)
                    .IsRequired().HasMaxLength(20);
                
                option.Property(b => b.PostalAddress)
                    .IsRequired().HasMaxLength(50);
                
                option.Property(b => b.PostalCode)
                        .IsRequired().HasMaxLength(50);

                option.Property(b => b.NationalCode)
                      .IsRequired().HasMaxLength(10);

                option.OwnsOne(x => x.PhoneNumber, option2 =>
                {
                    option2.Property(x => x.Value)
                    .HasColumnName("PhoneNumber")
                    .HasMaxLength(11);

                });
            });
        }
    }
}
