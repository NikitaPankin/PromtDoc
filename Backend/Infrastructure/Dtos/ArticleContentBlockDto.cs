using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Dtos
{
    public class ArticleContentBlockDto
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public string Heading { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Example { get; set; } = string.Empty;
    }
}
