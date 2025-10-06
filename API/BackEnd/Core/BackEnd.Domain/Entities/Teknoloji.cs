using BackEnd.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Domain.Entities
{
    public class Teknoloji : EntityBase
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<ProjectTeknoloji> ProjectTeknolojiler { get; set; } = new List<ProjectTeknoloji>();
    }
}
