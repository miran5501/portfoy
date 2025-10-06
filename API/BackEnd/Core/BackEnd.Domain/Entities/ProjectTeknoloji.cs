using BackEnd.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Domain.Entities
{
    public class ProjectTeknoloji : EntityBase
    {
        public Guid ProjectId { get; set; }

        public Guid TeknolojiId { get; set; }

        public Project Project { get; set; }

        public Teknoloji Teknoloji { get; set; }
    }
}
