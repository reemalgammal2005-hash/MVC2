using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC02.Entity;

namespace MVC02.Context.Configration
{
    
    
        public class MrmberConfigration : GymUserConfigration<Member>, IEntityTypeConfiguration<Member>
        {
            public new void Configure(EntityTypeBuilder<Member> builder)
            {
                builder.Property(X => X.CreatedAt).HasColumnName("HireDate").HasDefaultValueSql("GETDATE()");
                base.Configure(builder);
            }
        }
    }

