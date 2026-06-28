using Infrastructure.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Dtos
{
    public class TenantPageDto
    {
        public string Domain { get; set; } = string.Empty;
        public List<CourseSummaryDto> Courses { get; set; } = new();
    }
}
