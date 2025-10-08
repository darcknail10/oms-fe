using OMS_WASM.Enum;

namespace OMS_WASM.DTO
{
    public class TimelineDto
    {
        public string Status { get; set; }
        public string Date_Created { get; set; }
        public string Remarks { get; set; }
        public MudBlazor.Color TimeColor { get; set; } = MudBlazor.Color.Success;
        public MudBlazor.Severity TimeSeverity { get; set; } = MudBlazor.Severity.Success;
        public string chhbgcolor { get; set; } = CHHBGColors.Primary_1;

        public string User_Created { get; set; }
        public string User_Created_Username { get; set; }

        public string User_ImageByteArray { get; set; }
    }
}
