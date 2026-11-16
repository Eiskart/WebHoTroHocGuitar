using System.ComponentModel.DataAnnotations;

namespace WebAppHoTroHocGuitar.Models
{
    public class NguoiDung
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string Username { get; set; }
        public byte[] MatKhau { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
