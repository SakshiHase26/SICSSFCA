using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{
    [Table("Student")]
    public class StudentModel
    {
        [Key]
        public int StudID { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        [Display(Name = "Student Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Student PhoneNo")]
        [StringLength(10, ErrorMessage = "Phone number must be 10 digits", MinimumLength = 10)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Card ID is required")]
        [Display(Name = "Student Card ID")]
        public string CardID { get; set; }

        [Required(ErrorMessage = "Card Type is required")]
        [Display(Name = "Student Card Type")]
        public string CardType { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        [DataType(DataType.Date)]
        public DateTime IssuedDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //[Required(ErrorMessage = "Image path is required")]
        //[Display(Name = "Student Image Path")]
        public string ImagePath { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        public string ClassName { get; set; }
        public virtual ICollection<QRScanRecordsModel> QRScanRecords { get; set; }
        public virtual ICollection<AccessLogsModel> AccessLogs { get; set; }
        public virtual ICollection<AttendanceModel> Attendance { get; set; }
    }
}
