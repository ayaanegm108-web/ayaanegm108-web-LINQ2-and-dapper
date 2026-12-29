using System;
using System.Collections.Generic;
using System.Text;

namespace LmsDapper
{
    public class Section
    {
        public long Id { get; set; }
        public int CourseId { get; set; }
        public string SectionCode { get; set; } = "";
        public Course Course { get; set; } = null!;
    }
}
