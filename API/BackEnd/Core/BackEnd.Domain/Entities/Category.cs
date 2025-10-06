using BackEnd.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Domain.Entities
{
    public class Category : EntityBase
    {
        public string Name { get; set; }                // Örn: Web, Mobil, API, Oyun
        public ICollection<Project> Projects { get; set; }
    }
}
