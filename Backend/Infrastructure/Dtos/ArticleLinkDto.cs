using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Dtos
{
    public class ArticleLinkDto
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
