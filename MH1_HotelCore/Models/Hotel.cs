using System.ComponentModel.DataAnnotations;

namespace fwpf_users.Models
{
    public class Hotel
    {

        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = "فندق جويل الواحة 2";
        public string Code { get; set; } = "GOH2";
        public string Description { get; set; } = "فندق جويل الواحة 2 - العاصمة الإدارية";

        public override string ToString() => $"{Name} ({Code})";
    }
}
