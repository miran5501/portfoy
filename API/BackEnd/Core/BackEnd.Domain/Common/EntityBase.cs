using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Domain.Common
{
    public abstract class EntityBase : IEntityBase
    {
        public Guid Id { get; set; } = Guid.NewGuid();  // Dağıtık sistem uyumlu
        public DateTime CreatedTime { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedTime { get; set; }  // Nullable
        public DateTime? DeletedTime { get; set; }  // Nullable
        public bool IsDeleted { get; set; } = false;
    }
}

