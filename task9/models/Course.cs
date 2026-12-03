using System;
using System.Collections.Generic;
using System.Text;

namespace task9.models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string? Description { get; set; }
        public int EndDate { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int StartDate { get; set; }
    }
}
