using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class RoomsDto
    {
        public long fld_index { get; set; }
        public string fld_referenceNumber { get; set; }
        public string fld_locationTypeDetId { get; set; }
        public string fld_floor_no { get; set; }
        public string fld_room_no { get; set; }
        public string fld_status { get; set; }
        public string fld_site { get; set; }
        public string fld_group_area { get; set; }
    }
}
