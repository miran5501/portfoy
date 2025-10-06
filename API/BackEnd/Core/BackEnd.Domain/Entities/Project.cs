using BackEnd.Domain.Common;
using System;
using System.Collections.Generic;

namespace BackEnd.Domain.Entities
{
    public class Project : EntityBase
    {
        public Project() { }

        public Project(string title, string shortDescription, string longDescription, Guid categoryId)
        {
            Title = title;
            ShortDescription = shortDescription;
            LongDescription = longDescription;
            CategoryId = categoryId;
        }

        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;

        public Guid CategoryId { get; set; }                  // Guid olarak düzeltildi
        public Category Category { get; set; } = null!;       // EF Core dolduracak

        public ICollection<ProjectTeknoloji> ProjectTeknolojiler { get; set; } = new List<ProjectTeknoloji>();

        public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
        public ICollection<ProjectFile> Files { get; set; } = new List<ProjectFile>();
    }
}
