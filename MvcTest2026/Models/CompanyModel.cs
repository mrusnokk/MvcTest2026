using System.ComponentModel.DataAnnotations;

namespace MvcTest2026.Models
{
    public class CompanyModel
    {
        [Required(ErrorMessage ="Nazev je povinny!")]
        [MaxLength(100)]
        public string Nazev { get; set; }
        [Required(ErrorMessage = "Dic je povinny!")]
        public string Dic { get; set; }
        [RegularExpression(@"^\d{1,}$")]
        [Required(ErrorMessage = "Pocet je povinny!")]
        public int PocetZamestnancu { get; set; }
        [Required(ErrorMessage = "je povinny!")]
        public string PravniForma { get; set; }
        [MaxLength(1000)]
        public string Poznamka { get; set; }
    }
}
