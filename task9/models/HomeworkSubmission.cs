using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace task9.models
{
   
        [PrimaryKey(nameof(HomeworkId))]
    internal class HomeworkSubmission
    {
        public int HomeworkId { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }
        public string Content { get; set; }
        public string ContentType { get; set; }
        public string SubmissionTime { get; set; }
        public ContentType ContentTypes { get; set; }

    }
}
