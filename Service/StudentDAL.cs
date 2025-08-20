using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using WebApplication6.Models;

namespace WebApplication6.Service
{
    public class StudentDAL
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        public List<StudentModel> GetUsers()
        {
            cmd = new SqlCommand("Select_all_stud", con);
            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            List<StudentModel> list = new List<StudentModel>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new StudentModel
                {
                    StudID = Convert.ToInt32(dr["StudID"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    PhoneNumber = dr["PhoneNumber"].ToString(),
                    CardID = dr["CardID"].ToString(),
                    CardType = dr["CardType"].ToString(),
                    IsActive = Convert.ToBoolean(dr["IsActive"]),
                    IssuedDate = Convert.ToDateTime(dr["IssuedDate"]),
                    CreatedAt = Convert.ToDateTime(dr["CreatedAt"]),
                    ImagePath = dr["ImagePath"] != DBNull.Value ? dr["ImagePath"].ToString() : null,
                    ClassName = dr["CLassName"].ToString()


                });
            }
            return list;
        }

        public bool InsertUser(StudentModel user)
        {
            try
            {
                cmd = new SqlCommand("Insert_stud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@CardID", user.CardID);
                cmd.Parameters.AddWithValue("@CardType", string.IsNullOrEmpty(user.CardType) ? "QR" : user.CardType);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@IssuedDate", user.IssuedDate);
               // cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                cmd.Parameters.AddWithValue("@ImagePath", user.ImagePath);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);


                con.Open();
                int r = cmd.ExecuteNonQuery();
                if (r > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public bool UpdateUser(StudentModel user)
        {
            try
            {
                cmd = new SqlCommand("Update_stud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Assuming UserID is the primary key
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@CardID", user.CardID);
                cmd.Parameters.AddWithValue("@CardType", user.CardType);
                cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
                cmd.Parameters.AddWithValue("@IssuedDate", user.IssuedDate);
                cmd.Parameters.AddWithValue("@ImagePath", user.ImagePath);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);
                //cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
                cmd.Parameters.AddWithValue("@StudID", user.StudID);

                con.Open();
                int r = cmd.ExecuteNonQuery();
                if (r > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public int DeleteUser(int Id)
        {
            try
            {
                cmd = new SqlCommand("Delete_stud", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudID", Id);
                con.Open();
                return cmd.ExecuteNonQuery();

            }
            catch (Exception)
            {
                throw;
            }
        }


        //public StudentModel Select_stud_by_id(string cardId)
        //{
        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand("dbo.Select_stud_by_id", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@CardID", cardId);

        //        con.Open();
        //        using (SqlDataReader reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                return new StudentModel
        //                {
        //                    StudID = reader.GetInt32(reader.GetOrdinal("StudID")),
        //                    Name = reader["Name"].ToString(),
        //                    PhoneNumber = reader["PhoneNumber"].ToString(),
        //                    ImagePath = reader["ImagePath"]?.ToString()
        //                };
        //            }
        //        }
        //    }
        //    return null;
        //}
        //public StudentModel Select_stud_by_id(string cardId)
        //{
        //    Console.WriteLine("Fetching student with CardID: " + cardId);

        //    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand("dbo.Select_stud_by_id", con))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@CardID", cardId);

        //        con.Open();
        //        using (SqlDataReader reader = cmd.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                var student = new StudentModel
        //                {
        //                    StudID = reader.GetInt32(reader.GetOrdinal("StudID")),
        //                    Name = reader["Name"].ToString(),
        //                    PhoneNumber = reader["PhoneNumber"].ToString(),
        //                    ImagePath = reader["ImagePath"]?.ToString()
        //                };
        //                Console.WriteLine("Student found: " + student.Name);
        //                return student;
        //            }
        //        }
        //    }

        //    Console.WriteLine("No student found for CardID: " + cardId);
        //    return null;
        //}
        public StudentModel Select_stud_by_id(string cardId)
        {
            if (string.IsNullOrEmpty(cardId)) // Check for null or empty CardID
            {
                Console.WriteLine("Error: CardID is null or empty.");
                return null;
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("dbo.Select_stud_by_id", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CardID", cardId); // Ensure CardID is passed correctly

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new StudentModel
                        {
                            StudID = reader.GetInt32(reader.GetOrdinal("StudID")),
                            Name = reader["Name"].ToString(),
                            PhoneNumber = reader["PhoneNumber"].ToString(),
                            ImagePath = reader["ImagePath"]?.ToString()
                        };
                    }
                }
            }
            return null;
        }
        public string GenerateUniqueCardID()
        {
            using (var db = new Data.ApplicationDbContext()) // Replace with your actual DbContext
            {
                var lastStudent = db.Student
                                    .Where(s => s.CardID.StartsWith("CID")) // Ensure only valid IDs are considered
                                    .OrderByDescending(s => s.StudID)
                                    .FirstOrDefault();

                if (lastStudent != null && lastStudent.CardID.Length > 3)
                {
                    string lastCardID = lastStudent.CardID.Substring(3); // Extract numeric part
                    if (int.TryParse(lastCardID, out int lastCardNumber))
                    {
                        return "CID" + (lastCardNumber + 1).ToString("D3"); // Generate next ID e.g., "CID002"
                    }
                }

                return "CID001"; // Default if no valid CardID exists
            }
        }








    }

}