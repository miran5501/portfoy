using BackEnd.Domain.Common;
using System;

namespace BackEnd.Domain.Entities
{
    public class ProjectImage : EntityBase
    {
        public string ImagePath { get; set; } = string.Empty;   // /uploads/images/...

        public Guid ProjectId { get; set; }                    // Guid olarak düzeltildi
        public Project Project { get; set; } = null!;          // EF Core dolduracak
    }
}
