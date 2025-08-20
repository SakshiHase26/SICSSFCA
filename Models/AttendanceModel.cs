using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
    [Table("Attendance")]
    public class AttendanceModel
    {
        [Key]
        public int AttendanceID { get; set; }

        [ForeignKey("Student")]
        public int StudID { get; set; }  // Foreign key reference

        public string ClassName { get; set; }

        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }

        public string Status { get; set; }

        public virtual StudentModel Student { get; set; }
    }
}

    
