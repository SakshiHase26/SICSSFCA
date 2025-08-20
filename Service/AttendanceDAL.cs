using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using WebApplication6.Models;

namespace WebApplication3.Service
{
    public class AttendanceDAL
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        public List<AttendanceModel> GetUsers()
        {
            cmd = new SqlCommand("Select_All_Attendance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            List<AttendanceModel> list = new List<AttendanceModel>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new AttendanceModel
                {
                    AttendanceID = Convert.ToInt32(dr["AttendanceID"]),
                    StudID = Convert.ToInt32(dr["StudID"]),
                    ClassName = dr["ClassName"].ToString(),
                    Status = dr["Status"].ToString(),
                    EntryTime = Convert.ToDateTime(dr["EntryTime"]),
                    ExitTime = dr["ExitTime"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ExitTime"])



                });
            }
            return list;
        }

        public bool InsertUser(AttendanceModel user)
        {
            try
            {
                cmd = new SqlCommand("Insert_Attendance", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StudID", user.StudID);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);
                //cmd.Parameters.AddWithValue("@EntryTime", user.EntryTime);
                cmd.Parameters.AddWithValue("@Status", user.Status);


   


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

        public bool UpdateUser(AttendanceModel user)
        {
            try
            {
                cmd = new SqlCommand("Update_Attendance", con);
                cmd.CommandType = CommandType.StoredProcedure;
                // Assuming `UserID` is the primary key
                cmd.Parameters.AddWithValue("@AttendanceID", user.AttendanceID);
                cmd.Parameters.AddWithValue("@StudID", user.StudID);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);
                cmd.Parameters.AddWithValue("@Status", user.Status);
                //cmd.Parameters.AddWithValue("@EntryTime", user.EntryTime);
                //cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
             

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
                cmd = new SqlCommand("Delete_Attendance", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttendanceID", Id);
                con.Open();
                return cmd.ExecuteNonQuery();

            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}

