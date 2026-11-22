using Microsoft.EntityFrameworkCore;
using System.ClientModel.Primitives;
using System.Security.Cryptography;
using WebAppHoTroHocGuitar.Models;

namespace WebAppHoTroHocGuitar.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        public DbSet<WebAppHoTroHocGuitar.Models.NguoiDung> NguoiDungs { get; set; }
        public DbSet<WebAppHoTroHocGuitar.Models.Note> Notes { get; set; }
        public NguoiDung? NguoiDung_CT(int Id)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@Id", Id)
            };
            return NguoiDungs.FromSqlRaw("NguoiDung_CT @Id", p).ToList().FirstOrDefault();
        }
        public byte NguoiDung_DangNhap(string Username, string MatKhau)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NguoiDung_DangNhap";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@Username", Username));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", MatKhau));
            Database.OpenConnection();
            var reader = cmd.ExecuteReader();
            byte Id = 0;
            if (reader.Read())
            {
                Id = byte.Parse(reader["Id"].ToString());
            }
            Database.CloseConnection();
            return Id;
        }
        public int NguoiDung_Them(string username, string matKhau)
        {
            var conn = Database.GetDbConnection();
            var wasOpen = conn.State == System.Data.ConnectionState.Open;
            

            try
            {
                if (!wasOpen)
                {
                    Database.OpenConnection();
                }

                using var cmd = conn.CreateCommand();
                cmd.CommandText = "NguoiDung_Them";
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                var pUsername = cmd.CreateParameter();
                pUsername.ParameterName = "@Username";
                pUsername.Value = username;
                cmd.Parameters.Add(pUsername);

                var pMatKhau = cmd.CreateParameter();
                pMatKhau.ParameterName = "@MatKhau";
                pMatKhau.Value = matKhau;
                cmd.Parameters.Add(pMatKhau);

                var pNgayTao = cmd.CreateParameter();
                pNgayTao.ParameterName = "@NgayTao";
                pNgayTao.Value = DateTime.Now;
                cmd.Parameters.Add(pNgayTao);

                return cmd.ExecuteNonQuery();
            }
            finally
            {
                if (!wasOpen && conn.State == System.Data.ConnectionState.Open)
                {
                    Database.CloseConnection();
                }
            }
        }

        public List<Note> Note_DS()
        {
            return Notes.FromSqlRaw("EXEC Note_DS").ToList();
        }
        public Note? Note_CT(int NoteId)
        {
            var p = new[]
            {
                new Microsoft.Data.SqlClient.SqlParameter("@NoteId", NoteId)
            };
            return Notes.FromSqlRaw("EXEC Note_CT @NoteId", p).ToList().FirstOrDefault();
        }
        public int Note_Them(Note note)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Note_Them";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@UserId", note.UserId));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TieuDe", note.TieuDe));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NoiDung", note.NoiDung));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Note_Sua(Note note)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Note_Sua";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NoteId", note.NoteId));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@TieuDe", note.TieuDe));
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NoiDung", note.NoiDung));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
        public int Note_Xoa(int NoteId)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "Note_Xoa";
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.Add(new Microsoft.Data.SqlClient.SqlParameter("@NoteId", NoteId));
            Database.OpenConnection();
            var kq = cmd.ExecuteNonQuery();
            Database.CloseConnection();
            return kq;
        }
    }
}
