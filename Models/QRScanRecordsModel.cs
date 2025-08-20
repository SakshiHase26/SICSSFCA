using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication6.Models
{

    [Table("QRScanRecords")]
    public class QRScanRecordsModel
    {
        [Key]
        public int ID { get; set; }  // Ensure it's an identity column

        [ForeignKey("Student")]
        public int StudID { get; set; }  // Must match SQL type

        public string QRData { get; set; }

        public DateTime ScanTime { get; set; }

        public virtual StudentModel Student { get; set; } // If using relationships
    }

}

