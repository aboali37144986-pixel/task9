using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace task9.models
{
    internal class Resource
    {
        public int ResourceId { get; set; }
        public string Name { get; set; }
        public string ResourceType { get; set; }
        public string Url { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
        public ResourceType ResourceTypes { get; set; }
    }
}
