using System;
using System.Collections.Generic;
using System.Text;

namespace LmsDapper
{
    public class StudentProfile
    {
        public string StudentNumber { get; set; } = "";
        public User User { get; set; } = null!;
    }
}
