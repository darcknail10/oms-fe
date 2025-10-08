using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class RequestHeaderDto
    {
        [StringLength(250)]
        public string fld_requestId { get; set; }
        public long fld_index { get; set; }
        [StringLength(30)]
        public string fld_requestDateTime { get; set; }
        [StringLength(20)]
        public string fld_requestedBy { get; set; }

        [StringLength(15)]
        public string fld_accountNumber { get; set; }
        [StringLength(10)]
        public string fld_requestTypeId { get; set; }
        [StringLength(10)]
        public string fld_requestTransportModeId { get; set; }
        [StringLength(10)]
        public string fld_requestLocationFromId { get; set; }
        [StringLength(10)]
        public string fld_requestLocationToId { get; set; }

        public string fld_requestRemarks { get; set; }

        [StringLength(1)]
        public string fld_site { get; set; }
        [StringLength(10)]
        public string fld_FromlocationTypeId { get; set; }
        [StringLength(10)]
        public string fld_ToLocationTypeId { get; set; }

        [StringLength(150)]
        public string fld_patientName { get; set; }

        [StringLength(100)]
        public string fld_orderlyAvailable { get; set; }

        [StringLength(150)]
        public string fld_addon { get; set; }

        [StringLength(10)]
        public string fld_bday { get; set; }

        [StringLength(50)]
        public string fld_assigned { get; set; }

        [StringLength(30)]
        public string fld_assigned_date { get; set; }

        [StringLength(50)]
        public string fld_arrived { get; set; }

        [StringLength(30)]
        public string fld_arrived_date { get; set; }

        [StringLength(50)]
        public string fld_transported { get; set; }

        [StringLength(30)]
        public string fld_transported_date { get; set; }

        [StringLength(10)]
        public string fld_fromFloorNo { get; set; }

        [StringLength(10)]
        public string fld_toFloorNo { get; set; }

        [StringLength(50)]
        public string fld_status { get; set; }


        [StringLength(50)]
        public string fld_handoff { get; set; }

        [StringLength(30)]
        public string fld_handoff_date { get; set; }

        [StringLength(50)]
        public string fld_twohand { get; set; }

        [StringLength(30)]
        public string fld_twohand_date { get; set; }

        [StringLength(30)]
        public string fld_pickdt { get; set; }

        [StringLength(50)]
        public string fld_cancel { get; set; }

        [StringLength(30)]
        public string fld_cancel_date { get; set; }
        [StringLength(500)]
        public string fld_cancel_reason { get; set; }

        [StringLength(1)]
        public string fld_prio { get; set; }
        [StringLength(1)]
        public string fld_back { get; set; }
        [StringLength(500)]
        public string fld_arrived_ovreason { get; set; }
        [StringLength(500)]
        public string fld_handoff_ovreason { get; set; }
        [StringLength(500)]
        public string fld_twohand_ovreason { get; set; }
        [StringLength(500)]
        public string fld_transported_ovreason { get; set; }
        [StringLength(500)]
        public string fld_modifyreason { get; set; }
    }
}
