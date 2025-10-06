using BackEnd.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Persistence.Configurations
{
    public class ProjectTeknolojiConfiguration : IEntityTypeConfiguration<ProjectTeknoloji>
    {

        public void Configure(EntityTypeBuilder<ProjectTeknoloji> builder)
        {
            builder.HasKey(x => new { x.ProjectId, x.TeknolojiId });

            builder.HasOne(p => p.Project)
                .WithMany(pt => pt.ProjectTeknolojiler)
                .HasForeignKey(p => p.ProjectId).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.Teknoloji)
                .WithMany(pt => pt.ProjectTeknolojiler)
                .HasForeignKey(t => t.TeknolojiId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
