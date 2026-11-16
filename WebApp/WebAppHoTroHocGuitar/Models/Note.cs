using System.ComponentModel.DataAnnotations;

namespace WebAppHoTroHocGuitar.Models
{
    public class Note
    {
        [Key]
        public int NoteId { get; set; }
        public int UserId { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }

        
    }
}
