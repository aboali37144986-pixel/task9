using System;
using System.Collections.Generic;
using System.Text;

namespace task9.models
{
    internal class Student
    {
        public int StudentId { get; set; }

        public string Name { get; set; }
        public int? Birthday { get; set; }
        public int? PhoneNumber { get; set; }
        public int RegisteredOn { get; set; }
    }
}
