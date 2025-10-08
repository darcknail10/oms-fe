using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class OrderlyAssignedDto
    {
        public string fld_Id { get; set; }

        [Required]
        [StringLength(100)]
        public string fld_name { get; set; }

        [StringLength(100)]
        public string fld_remarks { get; set; }


        public int fld_count { get; set; }

        public bool fld_check { get; set; } = false;
        public string base64string { get; set; }
    }
}
