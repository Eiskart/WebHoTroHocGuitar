using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppHoTroHocGuitar.Models
{
    public class NguoiDung
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        [NotMapped]
        public byte[] MatKhau { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
