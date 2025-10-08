using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class RequestTypeDto
    {
        [StringLength(10)]
        public string fld_requestTypeId { get; set; }
        public long fld_index { get; set; }
        [StringLength(150)]
        public string fld_requestTypeDesc { get; set; }
        public bool fld_requestTypeStatus { get; set; }
        [StringLength(1)]
        public string fld_site { get; set; }
    }
}
