using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
    [Table("AccessLogs")]
    public class AccessLogsModel
    {
        [Key]
        public int LogID { get; set; }

        public string CardID { get; set; }

        public string ClassName { get; set; }

        public DateTime LogTime { get; set; } = DateTime.Now;

        public string Status { get; set; }

        // Foreig
        // n key reference to Student
        [ForeignKey("Student")]
        public int StudID { get; set; }
        public virtual StudentModel Student { get; set; }
    }
}