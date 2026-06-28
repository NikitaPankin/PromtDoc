using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteGenerator.Data.Entities
{
    public class Language
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public ICollection<Tenant> Tenants { get; set; } = new List<Tenant>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Article> Articles { get; set; } = new List<Article>();
        public ICollection<ArticleContentBlock> articleBlocks { get; set; } = new List<ArticleContentBlock>();
    }
}
