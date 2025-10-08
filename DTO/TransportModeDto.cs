using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OMS_WASM.DTO
{
    public class TransportModeDto
    {
        public string fld_requestTransportModeId { get; set; }
        public long fld_index { get; set; }
        public string fld_requestTransportModeDesc { get; set; }
        public bool fld_requestTransportModeStatus { get; set; }
        public string fld_site { get; set; }
    }
}
