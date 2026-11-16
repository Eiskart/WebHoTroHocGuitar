using Microsoft.EntityFrameworkCore;
using System.ClientModel.Primitives;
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
    }
}
