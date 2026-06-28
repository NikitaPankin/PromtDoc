using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class CourseList
    {
        public string Language { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public List<CourseInfo> Courses { get; set; } = new();
    }

    public class CourseInfo
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<string> TopicsCovered { get; set; } = new();
    }
}
