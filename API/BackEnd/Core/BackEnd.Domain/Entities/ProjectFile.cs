using BackEnd.Domain.Common;
using System;
using System.Collections.Generic;

namespace BackEnd.Domain.Entities
{
    public class ProjectFile : EntityBase
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;   // /uploads/files/...

        public Guid ProjectId { get; set; }                   // Guid olarak düzeltildi
        public Project Project { get; set; } = null!;         // EF Core dolduracak

        public ICollection<FileDownloadLog> DownloadLogs { get; set; } = new List<FileDownloadLog>();
    }
}
