using System.ComponentModel.DataAnnotations;

namespace WebCode.Models
{
    public class Material
    {
        [Key]
        public int Material_Id { get; set; }
        public string Material_Name { get; set; }
        public int Cost { get; set; }
        public bool Material_IN {  get; set; }
        public bool Material_Out { get; set; }

        public DateTime Date_Time { get; set; }
        public string Description { get; set; }
    }
}
