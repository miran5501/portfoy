using BackEnd.Domain.Common;
using System;

namespace BackEnd.Domain.Entities
{
    public class FileDownloadLog : EntityBase
    {
        public Guid ProjectFileId { get; set; }          // FK Guid oldu
        public ProjectFile ProjectFile { get; set; }

        public Guid? UserId { get; set; }                // İndiren kullanıcı (zorunlu değil, Guid FK)
        public User? User { get; set; }

        public string? IpAddress { get; set; }           // Ziyaretçi IP’si
        public DateTime DownloadedAt { get; set; } = DateTime.UtcNow; // default UTC
    }
}
