using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteGenerator.Data.Entities
{
    public class ArticleLink
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public Article? Article { get; set; }

        public string Url { get; set; } = string.Empty;
    }
}
