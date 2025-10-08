using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class CHHFloorsDto
    {
        public int Id { get; set; }
        public string fld_floorRefNo { get; set; }
        public string fld_floorNo { get; set; }
        public string fld_floorStatus { get; set; }
        public string fld_site { get; set; }
    }
}
