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
    public class AccessLogsDAL
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        public List<AccessLogsModel> GetUsers()
        {
            cmd = new SqlCommand("Select_All_AccessLogs", con);
            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            List<AccessLogsModel> list = new List<AccessLogsModel>();
            foreach (DataRow dr in dt.Rows)
            {
                list.Add(new AccessLogsModel
                {
                    LogID = Convert.ToInt32(dr["LogID"]),
                    CardID = dr["CardID"].ToString(),
                    ClassName = dr["ClassName"].ToString(),
                   LogTime = Convert.ToDateTime(dr["LogTime"]),
                    Status= dr["Status"].ToString(),




                });
            }
            return list;
        }

        public bool InsertClass(AccessLogsModel user)
        {
            try
            {
                cmd = new SqlCommand("Insert_AccessLog", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CardID", user.CardID);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);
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

        public bool UpdateClass(AccessLogsModel user)
        {
            try
            {
                cmd = new SqlCommand("Update_AccessLog", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LogID", user.LogID);
                cmd.Parameters.AddWithValue("@CardID", user.CardID);
                cmd.Parameters.AddWithValue("@ClassName", user.ClassName);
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


        public int DeleteClass(int Id)
        {
            try
            {
                cmd = new SqlCommand("Delete_AccessLog", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LogID", Id);
                con.Open();
                return cmd.ExecuteNonQuery();

            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool AddAccessLogAndAttendance(string cardID, string className)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("AddAccessLogAndAttendance", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CardID", cardID);
                    cmd.Parameters.AddWithValue("@ClassName", className);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                con.Close();
            }
        }
    }

}