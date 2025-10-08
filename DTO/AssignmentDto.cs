using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class AssignmentDto
    {
        public long fld_index { get; set; }
        public string fld_referenceNumber { get; set; }
        public string fld_userId { get; set; }
        public string fld_username { get; set; }
    }
}
