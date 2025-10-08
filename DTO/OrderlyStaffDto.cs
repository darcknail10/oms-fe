using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class OrderlyStaffDto
    {
        public string fld_Id { get; set; }
        public long fld_index { get; set; }
        [StringLength(100)]
        public string fld_name { get; set; }
        public bool fld_active { get; set; }
        [StringLength(50)]
        public string fld_requestAssignmentStatus { get; set; }
        [StringLength(30)]
        public string fld_requestAssignmentDateTime { get; set; }
        [StringLength(250)]
        public string fld_requestId { get; set; }
        [StringLength(10)]
        public string fld_requestTypeId { get; set; }
        [StringLength(10)]
        public string fld_requestTransportModeId { get; set; }
        [StringLength(10)]
        public string fld_requestLocationFromId { get; set; }
        [StringLength(10)]
        public string fld_requestLocationToId { get; set; }
        [StringLength(20)]
        public string fld_requestedBy { get; set; }
        [StringLength(100)]
        public string fld_addOn { get; set; }
        [StringLength(30)]
        public string fld_task { get; set; }
        [StringLength(100)]
        public string fld_remarks { get; set; }
        [StringLength(1)]
        public string fld_site { get; set; }
    }
}
