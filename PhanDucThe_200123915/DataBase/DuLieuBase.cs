using PhanDucThe_200123915.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PhanDucThe_200123915.DataBase
{
    public class DuLieuBase
    {
        public List<SanPham> baseListSanPham ()
        {
            List<SanPham> result = new List<SanPham>();
            SqlConnection sqlConnection = Connection.GetConnection();
            SqlCommand cmd = new SqlCommand("sp_GetAllSanPham", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                sqlConnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SanPham item = new SanPham();
                    item.MaSanPham = reader["MaSanPham"].ToString();
                    item.TenSP = reader["TenSP"].ToString();
                    item.MaL = reader["MaL"].ToString();
                    item.MaSX = reader["MaSX"].ToString();
                    item.Gia = double.Parse(reader["Gia"].ToString());
                    item.GhiChu = reader["GhiChu"].ToString();
                    item.Hinh = reader["Hinh"].ToString();
                    result.Add(item);
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                sqlConnection.Close();
            }
            return result;
        }

        public SanPham getSanPhamById(string maSanPham)
        {
            SanPham result = new SanPham();
            SqlConnection sqlConnection = Connection.GetConnection();
            SqlCommand cmd = new SqlCommand("getSanPhamByid", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;
            try
            {
                cmd.Parameters.AddWithValue("@maSanPham", maSanPham);
                sqlConnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    result.MaSanPham = reader["MaSanPham"].ToString();
                    result.TenSP = reader["TenSP"].ToString();
                    result.MaL = reader["MaL"].ToString();
                    result.MaSX = reader["MaSX"].ToString();
                    result.Gia = double.Parse(reader["Gia"].ToString());
                    result.GhiChu = reader["GhiChu"].ToString();
                    result.Hinh = reader["Hinh"].ToString();
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("SQL Error: " + ex.Message, ex);
            }
            finally
            {
                sqlConnection.Close();
            }


            return result;
        }

        public bool check(string std, string password)
        {
            SqlConnection sqlConnection = Connection.GetConnection();
            SqlCommand cmd = new SqlCommand("checkUser", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                cmd.Parameters.AddWithValue("@std", std);
                cmd.Parameters.AddWithValue("@mk", password);
                sqlConnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        public List<SanPham> fillterProduct(string loaiSanPham, double fromPrice, double toPrice)
        {
            List<SanPham> result = new List<SanPham>();
            SqlConnection sqlConnection = Connection.GetConnection();
            SqlCommand cmd = new SqlCommand("filterProduct", sqlConnection);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                sqlConnection.Open();
                cmd.Parameters.AddWithValue("@maloai", loaiSanPham);
                cmd.Parameters.AddWithValue("@fromprice", fromPrice);
                cmd.Parameters.AddWithValue("@toprice", toPrice);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    SanPham item = new SanPham();
                    item.MaSanPham = reader["MaSanPham"].ToString();
                    item.TenSP = reader["TenSP"].ToString();
                    item.MaL = reader["MaL"].ToString();
                    item.MaSX = reader["MaSX"].ToString();
                    item.Gia = double.Parse(reader["Gia"].ToString());
                    item.GhiChu = reader["GhiChu"].ToString();
                    item.Hinh = reader["Hinh"].ToString();
                    result.Add(item);
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                sqlConnection.Close();
            }
            return result;
        }
    }
}