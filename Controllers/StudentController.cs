using WebApplication6.Models;
using System.Web.Mvc;
using WebApplication6.Service;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Web;
using System;
using System.Linq;
using Newtonsoft.Json;

using System.Net;
using System.Web.Configuration;
using QRCoder;

using WebApplication6.Data;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using System.Data.Entity.Infrastructure;
using Microsoft.Ajax.Utilities;
using System.Collections.Generic;
using System.Web.SessionState;

using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;


namespace WebApplication6.Controllers
{
   
    public class StudentController : Controller
    {

        private readonly Data.ApplicationDbContext _context;

        public StudentController()
        {
            _context = new Data.ApplicationDbContext(); // Ensure this is initialized
        }

        readonly StudentDAL studentDAL = new StudentDAL();

        //GET: User
        //public ActionResult List()
        //{
        //    var students = db.Student.ToList(); // Fetch students from DB
        //    return View(students);
        //}
     
        public ActionResult List()
        {
            var students = _context.Student.ToList(); // Ensure this is fetching data
            if (!students.Any())
            {
                ViewBag.Message = "No students found in the database.";
            }
            return View(students);
        }





        public ActionResult Create()
        {
            return View();
        }
        //[HttpPost]
        //public ActionResult Create(StudentModel user, HttpPostedFileBase ImageFile)
        //{
        //    if (ImageFile != null && ImageFile.ContentLength > 0)
        //    {
        //        string fileName = Path.GetFileName(ImageFile.FileName);
        //        string filePath = Path.Combine(Server.MapPath("~/"), fileName);
        //        ImageFile.SaveAs(filePath);
        //        user.ImagePath = fileName;
        //    }

        //    if (studentDAL.InsertUser(user))
        //    {
        //        TempData["InsertMsg"] = "<script>alert('User saved successfully.')</script>";
        //        return RedirectToAction("List");
        //    }

        //    TempData["InsertErrorMsg"] = "<script>alert('Data not saved.')</script>";
        //    return View();
        //}
        //[HttpPost]
        //public ActionResult Create(StudentModel user, HttpPostedFileBase ImageFile)
        //{
        //    // Handle Image Upload
        //    if (ImageFile != null && ImageFile.ContentLength > 0)
        //    {
        //        string fileName = Path.GetFileName(ImageFile.FileName);
        //        string filePath = Path.Combine(Server.MapPath("~/"), fileName);
        //        ImageFile.SaveAs(filePath);
        //        user.ImagePath = fileName;
        //    }

        //    // Generate a unique CardID automatically
        //    user.CardID = studentDAL.GenerateUniqueCardID();

        //    // Save User
        //    if (studentDAL.InsertUser(user))
        //    {
        //        TempData["InsertMsg"] = "<script>alert('User saved successfully.')</script>";
        //        return RedirectToAction("List");
        //    }

        //    TempData["InsertErrorMsg"] = "<script>alert('Data not saved.')</script>";
        //    return View();
        //}
        private readonly Data.ApplicationDbContext db = new Data.ApplicationDbContext();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StudentModel user, HttpPostedFileBase ImageFile)
        {
           
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // ✅ Handle Image Upload
                        if (ImageFile != null && ImageFile.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(ImageFile.FileName);
                            string filePath = Path.Combine(Server.MapPath("~/"), fileName);
                            ImageFile.SaveAs(filePath);
                            user.ImagePath = fileName;


                        }
                            // ✅ Generate a unique CardID automatically
                            user.CardID = studentDAL.GenerateUniqueCardID();
                        user.CardType = "QR";
                        user.IssuedDate = DateTime.Now;

                        // ✅ Save Student Data
                        if (!studentDAL.InsertUser(user))
                        {
                            transaction.Rollback();
                            TempData["InsertErrorMsg"] = "<script>alert('Data not saved.')</script>";
                            return View(user);
                        }

                        // ✅ Register Student as a User
                        RegisterViewModel newUser = new RegisterViewModel
                        {
                            Email = user.Email,
                            Password = "User@123",
                            ConfirmPassword = "User@123"
                        };

                        var accountController = DependencyResolver.Current.GetService<AccountController>();
                        var result = accountController.Register(newUser).Result;

                        if (result != null)
                        {
                            transaction.Commit();
                            TempData["InsertMsg"] = "<script>alert('User saved successfully.')</script>";
                            return RedirectToAction("List");
                        }
                        else
                        {
                            transaction.Rollback();
                            ModelState.AddModelError("", "Failed to create user account.");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error: " + ex.Message);
                    }
                }
            }
            return View(user);
        }



        public ActionResult Details(int Id)
        {
            var data = studentDAL.GetUsers().Find(a => a.StudID == Id);
            return View(data);
        }
        public ActionResult Edit(int Id)
        {
            var data = studentDAL.GetUsers().Find(a => a.StudID == Id);
            return View(data);
        }


        [HttpPost]
        public ActionResult Edit(StudentModel user, HttpPostedFileBase imageFile)
        {
            if (imageFile != null && imageFile.ContentLength > 0)
            {
                // Save the image to the server
                string fileName = Path.GetFileName(imageFile.FileName);
                string folderPath = Server.MapPath("~/img/");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                string filePath = Path.Combine(folderPath, fileName);
                imageFile.SaveAs(filePath);

                // Update the relative path in the database
                user.ImagePath = $"/img/{fileName}";
            }
            user.CardID = studentDAL.GenerateUniqueCardID();
            user.CardType = "QR";
            user.IssuedDate = DateTime.Now;

            if (studentDAL.UpdateUser(user))
            {
                TempData["UpdateMsg"] = "<script>alert('User updated successfully with image.')</script>";
                return RedirectToAction("List");
            }
            else
            {
                TempData["UpdateErrorMsg"] = "<script>alert('Data not updated.')</script>";
            }
            return View();
        }


        public ActionResult Delete(int id)
        {
            int r = studentDAL.DeleteUser(id);
            if (r > 0)
            {

                TempData["DeleteMsg"] = "<script>alert('User deleted sucessful..')</script>";
                return RedirectToAction("List");
            }
            else
            {
                TempData["DeleteErrorMsg"] = "<script>alert('Data not deleted..')</script>";
            }
            return View();
        }

        public ActionResult GenerateQRCode(string cardId)
        {
            Console.WriteLine("Received CardID: " + cardId); // Debugging log

            if (string.IsNullOrEmpty(cardId))
            {
                return Json(new { error = "Invalid CardID" }, JsonRequestBehavior.AllowGet);
            }

            StudentDAL studentDAL = new StudentDAL();
            var student = studentDAL.Select_stud_by_id(cardId); // Use CardID directly

            if (student == null)
                return Json(new { error = "Student not found" }, JsonRequestBehavior.AllowGet);

            // QR code data with essential details
            string qrData = $"ID:{student.StudID}|Name:{student.Name}|Phone:{student.PhoneNumber}";

            // Ensure directory for saving QR codes
            string folderPath = Server.MapPath("~/QRImages/");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            // Define the file name and path
            string fileName = $"QR_{student.StudID}.png"; // Use StudID for filename
            string filePath = Path.Combine(folderPath, fileName);

            // Generate QR code and save as PNG file
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.Q))
            using (QRCode qrCode = new QRCode(qrCodeData))
            using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
            {
                qrCodeImage.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }

            // Return the generated QR code's URL
            string qrUrl = Url.Content($"~/QRImages/{fileName}");
            return Json(new { message = "QR Code Generated", url = qrUrl }, JsonRequestBehavior.AllowGet);
        }






        public ActionResult QRCodeScanner()
        {
            return View(); // Returns the QRCodeScanner.cshtml view
        }



        [Route("Student/ValidateQRCode")]
        [HttpPost]
        public ActionResult ValidateQRCode(QRCodeValidationData request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.qrData))
            {
                return Json(new { isValid = false, message = "Invalid QR Code format." });
            }

            string qrData = request.qrData.Trim();
            int studentId = ExtractStudentID(qrData); // Extract Student ID

            if (studentId == 0)
            {
                return Json(new { isValid = false, message = "Invalid Student ID in QR Code." });
            }

            try
            {
                using (var db = new Data.ApplicationDbContext())
                {
                    var student = db.Student.FirstOrDefault(s => s.StudID == studentId);

                    if (student == null)
                    {
                        return Json(new { isValid = false, message = "Student not found!" });
                    }

                    // ✅ Check if student has already entered today
                    var existingAttendance = db.Attendance
                        .FirstOrDefault(a => a.StudID == studentId && DbFunctions.TruncateTime(a.EntryTime) == DbFunctions.TruncateTime(DateTime.Now));

                    if (existingAttendance != null)
                    {
                        // ✅ Student is leaving, update ExitTime
                        if (existingAttendance.ExitTime == null)
                        {
                            existingAttendance.ExitTime = DateTime.Now;
                            db.SaveChanges();
                            return Json(new { isValid = true, message = "Exit time recorded successfully!", studentName = student.Name });
                        }
                        else
                        {
                            return Json(new { isValid = false, message = "You have already exited today!" });
                        }
                    }
                    else
                    {
                        var newScan = new QRScanRecordsModel
                        {
                            StudID = studentId,
                            QRData = qrData,
                            ScanTime = DateTime.Now
                        };
                        db.QRScanRecords.Add(newScan);

                        // ✅ Insert into AccessLogs (Ensure StudID is assigned properly)
                        var newLog = new AccessLogsModel
                        {
                            StudID = studentId, // ✅ Fix: Assign StudID to maintain Foreign Key relation
                            CardID = student.CardID ?? "Unknown", // Avoid null value issues
                            ClassName = student.ClassName ?? "Unknown",
                            LogTime = DateTime.Now,
                            Status = "Present"
                        };
                        db.AccessLogs.Add(newLog);

                        // ✅ Insert Entry Record
                        var newAttendance = new AttendanceModel
                        {
                            StudID = studentId,
                            ClassName = student.ClassName ?? "Unknown",
                            EntryTime = DateTime.Now,

                            Status = "Present"
                        };
                        db.Attendance.Add(newAttendance);
                        db.SaveChanges();

                        return Json(new { isValid = true, message = "Entry recorded successfully!", studentName = student.Name });
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : "No inner exception.";
                return Json(new { isValid = false, message = "Server error: " + innerMessage });
            }
        }



        private int ExtractStudentID(string qrData)
        {
            try
            {
                var parts = qrData.Split('|'); // Split by '|'
                if (parts.Length > 0 && parts[0].StartsWith("ID:"))
                {
                    if (int.TryParse(parts[0].Replace("ID:", ""), out int id))
                    {
                        Console.WriteLine($"Extracted Student ID: {id}");
                        return id;
                    }
                }
                Console.WriteLine("Failed to extract Student ID.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error extracting Student ID: " + ex.Message);
                return 0;
            }
        }




        public string ProcessQRScan(string cardId, string qrData)
        {
            if (string.IsNullOrEmpty(cardId) || string.IsNullOrEmpty(qrData))
            {
                return "Invalid QR Code format.";
            }

            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                // 1️⃣ Get StudID from StudentModel Table
                int studId = GetStudIdByCardId(cardId, con);
                if (studId == 0)
                {
                    return "Student not found.";
                }

                // 2️⃣ Check if the student has already scanned today
                if (HasScannedToday(studId, con))
                {
                    return "You have already scanned today.";
                }

                // 3️⃣ Insert scan record immediately
                SaveScanRecord(studId, qrData, con);

                return "Scan successful.";
            }
        }

        // Get StudID from Card ID
        private int GetStudIdByCardId(string cardId, SqlConnection con)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT StudID FROM Student WHERE CardID = @CardID", con))
            {
                cmd.Parameters.AddWithValue("@CardID", cardId);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // Check if the student has already scanned today
        private bool HasScannedToday(int studId, SqlConnection con)
        {
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT COUNT(*) FROM QRScanRecords 
        WHERE StudID = @StudID AND CAST(ScanTime AS DATE) = CAST(GETDATE() AS DATE)", con))
            {
                cmd.Parameters.AddWithValue("@StudID", studId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0; // True if the student has already scanned today
            }
        }

        // Insert Scan Record
        private void SaveScanRecord(int studId, string qrData, SqlConnection con)
        {
            using (SqlCommand cmd = new SqlCommand(@"
        INSERT INTO QRScanRecords (StudID, QRData, ScanTime) 
        VALUES (@StudID, @QRData, GETDATE())", con))
            {
                cmd.Parameters.AddWithValue("@StudID", studId);
                cmd.Parameters.AddWithValue("@QRData", qrData);
                cmd.ExecuteNonQuery();
            }
        }

        [HttpPost]
        public ActionResult TestAddQRCodeRecord()
        {
            using (var db = new Data.ApplicationDbContext())
            {
                db.QRScanRecords.Add(new QRScanRecordsModel
                {
                    StudID = 1,  // Ensure Student ID=1 exists in Students table
                    QRData = "TestQRData",
                    ScanTime = DateTime.Now
                });
                db.SaveChanges();
            }

            return Json(new { success = true, message = "Test record added successfully!" });
        }


        //[HttpGet]
        //public ActionResult GetStudentReport(int studentId, DateTime? specificDate)
        //{
        //    using (var db = new Data.ApplicationDbContext())
        //    {
        //        var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
        //        if (student == null)
        //        {
        //            return Json(new { success = false, message = "Student not found!" }, JsonRequestBehavior.AllowGet);
        //        }

        //        var attendanceQuery = db.Attendance.Where(a => a.StudID == studentId);

        //        if (specificDate.HasValue)
        //        {
        //            DateTime targetDate = specificDate.Value.Date;
        //            attendanceQuery = attendanceQuery.Where(a => DbFunctions.TruncateTime(a.EntryTime) == targetDate);
        //        }

        //        var attendanceRecords = attendanceQuery
        //            .ToList()
        //            .Select(a => new
        //            {
        //                EntryTime = a.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"), // ✅ Include time
        //                ExitTime = a.ExitTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "Not Exited", // ✅ Exit Time
        //                Status = a.Status
        //            })
        //            .ToList();

        //        int totalPresentDays = db.Attendance
        //            .Where(a => a.StudID == studentId && a.Status == "Present")
        //            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //            .Distinct()
        //            .Count();

        //        int totalDays = db.Attendance
        //            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //            .Distinct()
        //            .Count();

        //        double attendancePercentage = totalDays == 0 ? 0 : (totalPresentDays / (double)totalDays) * 100;

        //        return Json(new
        //        {
        //            success = true,
        //            report = new
        //            {
        //                StudentName = student.Name,
        //                StudentID = student.StudID,
        //                Class = student.ClassName,
        //                TotalPresentDays = totalPresentDays,
        //                TotalWorkingDays = totalDays,
        //                AttendancePercentage = Math.Round(attendancePercentage, 2),
        //                AttendanceRecords = attendanceRecords
        //            }
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}




        //public ActionResult StudentReport(int studentId)
        //{
        //    using (var db = new Data.ApplicationDbContext())
        //    {
        //        var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
        //        if (student == null)
        //        {
        //            return HttpNotFound("Student not found!");
        //        }

        //        var attendanceRecords = db.Attendance
        //            .Where(a => a.StudID == studentId)
        //            .OrderBy(a => a.EntryTime) // Ensure records are in order
        //            .ToList() // ✅ Fetch data first, then apply conversion in C#
        //            .Select(a => new AttendanceRecordViewModel
        //            {
        //                EntryTime = a.EntryTime.ToString("yyyy-MM-dd"),
        //                // ✅ Now safely convert to string
        //                Status = a.Status
        //            })
        //            .ToList();

        //        int totalPresentDays = db.Attendance
        //            .Where(a => a.StudID == studentId && a.Status == "Present")
        //            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //            .Distinct()
        //            .Count();

        //        int totalDays = db.Attendance
        //            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //            .Distinct()
        //            .Count();

        //        double attendancePercentage = totalDays == 0 ? 0 : (totalPresentDays / (double)totalDays) * 100;

        //        var model = new StudentReportViewModel
        //        {
        //            StudentName = student.Name,
        //            StudentID = student.StudID,
        //            Class = student.ClassName,
        //            TotalPresentDays = totalPresentDays,
        //            TotalWorkingDays = totalDays,
        //            AttendancePercentage = Math.Round(attendancePercentage, 2),
        //            AttendanceRecords = attendanceRecords
        //        };

        //        return View(model);
        //    }
        //}

        //   [HttpGet]
        //   public ActionResult GetStudentReport(int studentId, DateTime? specificDate)
        //   {
        //       using (var db = new Data.ApplicationDbContext())
        //       {
        //           var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
        //           if (student == null)
        //           {
        //               return Json(new { success = false, message = "Student not found!" }, JsonRequestBehavior.AllowGet);
        //           }

        //           // Fetch all holidays
        //           var holidays = db.Holidays.AsNoTracking()
        //               .Select(h => DbFunctions.TruncateTime(h.Date))
        //               .ToList();

        //           // Fetch all recorded attendance dates for the student
        //           var recordedDates = db.Attendance
        //               .Where(a => a.StudID == studentId)
        //               .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //               .Distinct()
        //               .ToList();

        //           // If searching for a specific date
        //           if (specificDate.HasValue)
        //           {
        //               DateTime targetDate = specificDate.Value.Date;

        //               // 🚀 If the date is in the future, return "No Record"
        //               if (targetDate > DateTime.Now.Date)
        //               {
        //                   return Json(new { success = true, message = "No Record (Future Date)", report = new { AttendanceRecords = new List<object>() } }, JsonRequestBehavior.AllowGet);
        //               }

        //               // 🏖️ If it's a holiday, return "Holiday"
        //               if (holidays.Contains(targetDate))
        //               {
        //                   return Json(new { success = true, message = "Holiday", report = new { AttendanceRecords = new List<object>() } }, JsonRequestBehavior.AllowGet);
        //               }

        //               // 🔍 Check if the date is present in the attendance table
        //               if (!recordedDates.Contains(targetDate))
        //               {
        //                   return Json(new { success = true, message = "No Record", report = new { AttendanceRecords = new List<object>() } }, JsonRequestBehavior.AllowGet);
        //               }
        //           }

        //           // Fetch attendance records for the student
        //           var attendanceRecords = db.Attendance
        //.Where(a => a.StudID == studentId &&
        //            (!specificDate.HasValue ||
        //             DbFunctions.TruncateTime(a.EntryTime) == DbFunctions.TruncateTime(specificDate.Value)))
        //.AsNoTracking()
        //.Select(a => new
        //{
        //    EntryTime = a.EntryTime,
        //    ExitTime = a.ExitTime,
        //    Status = a.Status
        //})
        //.ToList() // ✅ Fetch data from database first
        //.Select(a => new
        //{
        //    EntryTime = a.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
        //    ExitTime = a.ExitTime != null ? a.ExitTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "Not Exited",
        //    Status = a.Status
        //})
        //.ToList();


        //           // Fetch total present days (count distinct days where status is "Present")
        //           int totalPresentDays = db.Attendance
        //               .Where(a => a.StudID == studentId && a.Status == "Present")
        //               .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //               .Distinct()
        //               .Count();

        //           // Total recorded attendance days
        //           int totalDays = recordedDates.Count;
        //           int totalHolidays = holidays.Count;
        //           int totalWorkingDays = totalDays - totalHolidays;

        //           // Calculate attendance percentage
        //           double attendancePercentage = totalWorkingDays == 0 ? 0 : (totalPresentDays / (double)totalWorkingDays) * 100;

        //           return Json(new
        //           {
        //               success = true,
        //               report = new
        //               {
        //                   StudentName = student.Name,
        //                   StudentID = student.StudID,
        //                   Class = student.ClassName,
        //                   TotalPresentDays = totalPresentDays,
        //                   TotalWorkingDays = totalWorkingDays,
        //                   AttendancePercentage = Math.Round(attendancePercentage, 2),
        //                   AttendanceRecords = attendanceRecords
        //               }
        //           }, JsonRequestBehavior.AllowGet);
        //       }
        //   }


        //   // GET: Student Report View
        //   public ActionResult StudentReport(int studentId)
        //   {
        //       using (var db = new Data.ApplicationDbContext())
        //       {
        //           var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
        //           if (student == null)
        //           {
        //               return HttpNotFound("Student not found!");
        //           }

        //           // Fetch holidays
        //           var holidays = db.Holidays.AsNoTracking().Select(h => DbFunctions.TruncateTime(h.Date)).ToList();

        //           // Fetch attendance records
        //           var attendanceRecords = db.Attendance
        //               .Where(a => a.StudID == studentId)
        //               .OrderBy(a => a.EntryTime)
        //               .AsNoTracking()
        //               .ToList()
        //               .Select(a => new AttendanceRecordViewModel
        //               {
        //                   EntryTime = a.EntryTime.ToString("yyyy-MM-dd"),
        //                   Status = a.Status
        //               })
        //               .ToList();

        //           // Get all unique attendance dates
        //           var allDates = db.Attendance
        //               .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //               .Distinct()
        //               .ToList();

        //           // Add Absent status for missing dates (excluding holidays)
        //           foreach (var date in allDates)
        //           {
        //               if (!attendanceRecords.Any(a => a.EntryTime == date.Value.ToString("yyyy-MM-dd")) && !holidays.Contains(date))
        //               {
        //                   attendanceRecords.Add(new AttendanceRecordViewModel
        //                   {
        //                       EntryTime = date.Value.ToString("yyyy-MM-dd"),
        //                       Status = "Absent"
        //                   });
        //               }
        //           }

        //           int totalPresentDays = db.Attendance
        //               .Where(a => a.StudID == studentId && a.Status == "Present")
        //               .Select(a => DbFunctions.TruncateTime(a.EntryTime))
        //               .Distinct()
        //               .Count();

        //           int totalDays = allDates.Count;
        //           int totalWorkingDays = totalDays - holidays.Count;  // Corrected: Subtract holidays instead of adding

        //           double attendancePercentage = totalWorkingDays == 0 ? 0 : (totalPresentDays / (double)totalWorkingDays) * 100;

        //           var model = new StudentReportViewModel
        //           {
        //               StudentName = student.Name,
        //               StudentID = student.StudID,
        //               Class = student.ClassName,
        //               TotalPresentDays = totalPresentDays,
        //               TotalWorkingDays = totalWorkingDays,
        //               AttendancePercentage = Math.Round(attendancePercentage, 2),
        [HttpGet]
        public ActionResult GetStudentReport(int studentId, DateTime? specificDate)
        {
            using (var db = new Data.ApplicationDbContext())
            {
                var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
                if (student == null)
                {
                    return Json(new { success = false, message = "Student not found!" }, JsonRequestBehavior.AllowGet);
                }

                // Fetch all holidays
                var holidays = db.Holidays.AsNoTracking()
                    .Select(h => DbFunctions.TruncateTime(h.Date))
                    .ToList();

                // Fetch all recorded attendance dates
                var attendanceRecordsRaw = db.Attendance
                    .Where(a => a.StudID == studentId)
                    .Select(a => new { a.EntryTime, a.ExitTime, a.Status })
                    .ToList();

                var recordedDates = attendanceRecordsRaw
                    .Select(a => a.EntryTime.Date)
                    .Distinct()
                    .ToList();

                // Find the start and end dates for the report
                DateTime startDate = recordedDates.Any() ? recordedDates.Min() : DateTime.Today;
                DateTime endDate = DateTime.Today; // Reports till today

                if (specificDate.HasValue)
                {
                    startDate = specificDate.Value.Date;
                    endDate = specificDate.Value.Date;
                }

                List<object> attendanceRecords = new List<object>();

                for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                {
                    if (holidays.Contains(date))
                    {
                        attendanceRecords.Add(new
                        {
                            EntryTime = date.ToString("yyyy-MM-dd"),
                            ExitTime = "Holiday",
                            Status = "Holiday"
                        });
                    }
                    else if (recordedDates.Contains(date))
                    {
                        var record = attendanceRecordsRaw.First(a => a.EntryTime.Date == date);
                        attendanceRecords.Add(new
                        {
                            EntryTime = record.EntryTime.ToString("yyyy-MM-dd HH:mm:ss"),
                            ExitTime = record.ExitTime.HasValue ? record.ExitTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "Not Exited",
                            Status = record.Status
                        });
                    }
                    else
                    {
                        attendanceRecords.Add(new
                        {
                            EntryTime = date.ToString("yyyy-MM-dd"),
                            ExitTime = "Not Available",
                            Status = "Absent"
                        });
                    }
                }

                // Calculate attendance stats
                int totalPresentDays = attendanceRecordsRaw
                    .Where(a => a.Status == "Present")
                    .Select(a => a.EntryTime.Date)
                    .Distinct()
                    .Count();

                int totalDays = (endDate - startDate).Days + 1;
                int totalWorkingDays = totalDays - holidays.Count(h => h >= startDate && h <= endDate);
                double attendancePercentage = totalWorkingDays == 0 ? 0 : (totalPresentDays / (double)totalWorkingDays) * 100;

                return Json(new
                {
                    success = true,
                    report = new
                    {
                        StudentName = student.Name,
                        StudentID = student.StudID,
                        Class = student.ClassName,
                        TotalPresentDays = totalPresentDays,
                        TotalWorkingDays = totalWorkingDays,
                        AttendancePercentage = Math.Round(attendancePercentage, 2),
                        AttendanceRecords = attendanceRecords
                    }
                }, JsonRequestBehavior.AllowGet);
            }
        }


        // GET: Student Report View
        public ActionResult StudentReport(int studentId)
        {
            using (var db = new Data.ApplicationDbContext())
            {
                var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
                if (student == null)
                {
                    return HttpNotFound("Student not found!");
                }

                // Fetch holidays
                var holidays = db.Holidays.AsNoTracking()
                    .Select(h => DbFunctions.TruncateTime(h.Date))
                    .ToList();

                // Fetch attendance records
                var attendanceRecords = db.Attendance
                    .Where(a => a.StudID == studentId)
                    .OrderBy(a => a.EntryTime)
                    .AsNoTracking()
                    .ToList()
                    .Select(a => new AttendanceRecordViewModel
                    {
                        EntryTime = a.EntryTime.ToString("yyyy-MM-dd"),
                        Status = a.Status
                    })
                    .ToList();

                // Get all unique attendance dates
                var allDates = db.Attendance
                    .Select(a => DbFunctions.TruncateTime(a.EntryTime))
                    .Distinct()
                    .ToList();

                // Add "Absent" status for missing dates (excluding holidays)
                foreach (var date in allDates)
                {
                    if (!attendanceRecords.Any(a => a.EntryTime == date.Value.ToString("yyyy-MM-dd")) && !holidays.Contains(date))
                    {
                        attendanceRecords.Add(new AttendanceRecordViewModel
                        {
                            EntryTime = date.Value.ToString("yyyy-MM-dd"),
                            Status = "Absent"
                        });
                    }
                }

                // Calculate attendance stats
                int totalPresentDays = db.Attendance
                    .Where(a => a.StudID == studentId && a.Status == "Present")
                    .Select(a => DbFunctions.TruncateTime(a.EntryTime))
                    .Distinct()
                    .Count();

                int totalDays = allDates.Count;
                int totalWorkingDays = totalDays - holidays.Count;  // Subtract holidays correctly
                double attendancePercentage = totalWorkingDays == 0 ? 0 : (totalPresentDays / (double)totalWorkingDays) * 100;

                var model = new StudentReportViewModel
                {
                    StudentName = student.Name,
                    StudentID = student.StudID,
                    Class = student.ClassName,
                    TotalPresentDays = totalPresentDays,
                    TotalWorkingDays = totalWorkingDays,
                    AttendancePercentage = Math.Round(attendancePercentage, 2),
                    AttendanceRecords = attendanceRecords
                };

                return View(model);
            }
        }



        [Authorize(Roles = "User")]
public ActionResult StudentDashboard(int studentId)
{
    using (var db = new Data.ApplicationDbContext())
    {
        // Ensure the student is logged in
        if (Session["StudentID"] == null || !int.TryParse(Session["StudentID"].ToString(), out int sessionStudentId) || sessionStudentId != studentId)
        {
            return RedirectToAction("Login", "Account");
        }

        var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
        if (student == null)
        {
            return HttpNotFound("Student not found!");
        }

        // Fetch holidays
        var holidays = db.Holidays
            .AsNoTracking()
            .Select(h => DbFunctions.TruncateTime(h.Date))
            .ToList();

        // Fetch attendance records
        var attendanceRecords = db.Attendance
            .Where(a => a.StudID == studentId)
            .OrderBy(a => a.EntryTime)
            .AsEnumerable()
            .Select(a => new AttendanceRecordViewModel
            {
                EntryTime = a.EntryTime.ToString("yyyy-MM-dd"),
                Status = a.Status
            })
            .ToList();

        // Get all unique attendance dates
        var allDates = db.Attendance
            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
            .Distinct()
            .ToList();

        // Add "Absent" status for missing dates (excluding holidays)
        foreach (var date in allDates)
        {
            if (!attendanceRecords.Any(a => a.EntryTime == date.Value.ToString("yyyy-MM-dd")) && !holidays.Contains(date))
            {
                attendanceRecords.Add(new AttendanceRecordViewModel
                {
                    EntryTime = date.Value.ToString("yyyy-MM-dd"),
                    Status = "Absent"
                });
            }
        }

        // Total present days
        int totalPresentDays = db.Attendance
            .Where(a => a.StudID == studentId && a.Status == "Present")
            .Select(a => DbFunctions.TruncateTime(a.EntryTime))
            .Distinct()
            .Count();

        // Total working days (excluding holidays)
        int totalWorkingDays = allDates.Count - holidays.Count;

        // Avoid division by zero
        double attendancePercentage = totalWorkingDays > 0
            ? (totalPresentDays * 100.0) / totalWorkingDays
            : 0;

        // Prepare the ViewModel
        var model = new StudentReportViewModel
        {
            StudentName = student.Name,
            StudentID = student.StudID,
            Class = student.ClassName,
            TotalPresentDays = totalPresentDays,
            TotalWorkingDays = totalWorkingDays,
            AttendancePercentage = Math.Round(attendancePercentage, 2),
            AttendanceRecords = attendanceRecords.OrderBy(a => a.EntryTime).ToList()
        };

        return View(model);
    }
}

// API for fetching attendance data as JSON
[HttpGet]
public JsonResult GetAttendanceData(int studentId)
{
    using (var db = new Data.ApplicationDbContext())
    {
        var attendanceRecords = db.Attendance
            .Where(a => a.StudID == studentId)
            .OrderBy(a => a.EntryTime)
            .AsEnumerable()
            .Select(a => new
            {
                EntryTime = a.EntryTime.ToString("yyyy-MM-dd"),
                Status = a.Status
            })
            .ToList();

        return Json(attendanceRecords, JsonRequestBehavior.AllowGet);
    }
}
        [Authorize(Roles = "User")]
        public JsonResult GetAttendanceReport(int studentId)
        {
            using (var db = new Data.ApplicationDbContext())
            {
                if (Session["StudentID"] == null || !int.TryParse(Session["StudentID"].ToString(), out int sessionStudentId) || sessionStudentId != studentId)
                {
                    return Json(new { error = "Unauthorized" }, JsonRequestBehavior.AllowGet);
                }

                var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
                if (student == null)
                {
                    return Json(new { error = "Student not found" }, JsonRequestBehavior.AllowGet);
                }

                int totalPresentDays = db.Attendance
                    .Where(a => a.StudID == studentId && a.Status == "Present")
                    .Select(a => DbFunctions.TruncateTime(a.EntryTime))
                    .Distinct()
                    .Count();

                int totalWorkingDays = db.Attendance
                    .Select(a => DbFunctions.TruncateTime(a.EntryTime))
                    .Distinct()
                    .Count();

                double attendancePercentage = totalWorkingDays > 0 ? (totalPresentDays * 100.0) / totalWorkingDays : 0;

                return Json(new
                {
                    StudentName = student.Name,
                    AttendancePercentage = Math.Round(attendancePercentage, 2)
                }, JsonRequestBehavior.AllowGet);
            }
        }



        public ActionResult ExportStudentReportPDF(int studentId)
        {
            using (var db = new Data.ApplicationDbContext())
            {
                var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
                if (student == null)
                {
                    return HttpNotFound("Student not found!");
                }

                var attendanceRecords = db.Attendance
                    .Where(a => a.StudID == studentId)
                    .OrderBy(a => a.EntryTime)
                    .AsNoTracking()
                    .Select(a => new { EntryTime = a.EntryTime, Status = a.Status })
                    .ToList();

                // Create PDF document
                Document doc = new Document();
                MemoryStream stream = new MemoryStream();
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // Title Font
                iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, iTextSharp.text.Font.BOLD);
                doc.Add(new Paragraph("Student Attendance Report", titleFont));
                doc.Add(new Paragraph($"Student Name: {student.Name}"));
                doc.Add(new Paragraph($"Class: {student.ClassName}"));
                doc.Add(new Paragraph(" "));

                // Table
                PdfPTable table = new PdfPTable(2);
                table.AddCell("Date");
                table.AddCell("Status");

                foreach (var record in attendanceRecords)
                {
                    table.AddCell(record.EntryTime.ToString("yyyy-MM-dd"));
                    table.AddCell(record.Status);
                }

                doc.Add(table);
                doc.Close();

                return File(stream.ToArray(), "application/pdf", "Student_Report.pdf");
            }
        }


        public ActionResult ExportStudentReportExcel(int studentId)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var db = new Data.ApplicationDbContext())
            {
                var student = db.Student.FirstOrDefault(s => s.StudID == studentId);
                if (student == null)
                {
                    return HttpNotFound("Student not found!");
                }

                var attendanceRecords = db.Attendance
                    .Where(a => a.StudID == studentId)
                    .OrderBy(a => a.EntryTime)
                    .AsNoTracking()
                    .Select(a => new { EntryTime = a.EntryTime, Status = a.Status })
                    .ToList();

                using (ExcelPackage package = new ExcelPackage())
                {
                    // ✅ Fix License Issue
                   

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Attendance Report");

                    // Headers
                    worksheet.Cells[1, 1].Value = "Student Attendance Report";
                    worksheet.Cells[2, 1].Value = "Student Name:";
                    worksheet.Cells[2, 2].Value = student.Name;
                    worksheet.Cells[3, 1].Value = "Class:";
                    worksheet.Cells[3, 2].Value = student.ClassName;

                    // Column Headers
                    worksheet.Cells[5, 1].Value = "Date";
                    worksheet.Cells[5, 2].Value = "Status";

                    int row = 6;
                    foreach (var record in attendanceRecords)
                    {
                        worksheet.Cells[row, 1].Value = record.EntryTime.ToString("yyyy-MM-dd");
                        worksheet.Cells[row, 2].Value = record.Status;
                        row++;
                    }

                    // AutoFit columns
                    worksheet.Cells.AutoFitColumns();

                    // Return as Excel file
                    var stream = new MemoryStream();
                    package.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Student_Report.xlsx");
                }
            }
        }

    

}


}









