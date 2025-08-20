using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
    public class StudentReportViewModel
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; }
        public string Class { get; set; }
        public int TotalPresentDays { get; set; }
        public int TotalWorkingDays { get; set; }
        public double AttendancePercentage { get; set; }
        public List<AttendanceRecordViewModel> AttendanceRecords { get; set; } = new List<AttendanceRecordViewModel>();
    }
}