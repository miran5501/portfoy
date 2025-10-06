using BackEnd.Domain.Common;
using System;

namespace BackEnd.Domain.Entities
{
    public class FormEntry : EntityBase
    {
        public string FullName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public Guid ProjectId { get; set; }       // FK tipi Guid oldu
        public Project Project { get; set; } = null!;
    }
}
