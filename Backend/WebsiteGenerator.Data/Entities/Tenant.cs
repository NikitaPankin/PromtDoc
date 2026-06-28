using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteGenerator.Data.Entities
{
    public class Tenant
    {
        public int Id { get; set; }
        public string Domain { get; set; } = string.Empty;
        public int LanguageId { get; set; }
        public Language? Language { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
