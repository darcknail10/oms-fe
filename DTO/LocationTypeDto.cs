using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class LocationTypeDto
    {
        public string fld_locationTypeId { get; set; }
        public string fld_locationTypeDesc { get; set; }
        public bool fld_locationTypeStatus { get; set; }
        public string fld_site { get; set; }
        public long fld_index { get; set; }
    }
}
