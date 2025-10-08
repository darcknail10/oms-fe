namespace OMS_WASM.DTO
{
    public class RequestHeaderDetailsDto
    {
        public string Request_ID { get; set; }
        public string Request_Type { get; set; }
        public string Transport_Mode { get; set; }
        public string PatientName { get; set; }
        public string Account_No { get; set; }
        public string Date_Of_Birth { get; set; }
        public string FROM_Location_Type { get; set; }
        public string FROM_Floor { get; set; }
        public string FROM_Floor_Code { get; set; }
        public string FROM_Room_Loc { get; set; }
        public string FROM_Room_Loc_Code { get; set; }
        public string TO_Location_Type { get; set; }
        public string TO_Floor { get; set; }
        public string TO_Floor_Code { get; set; }
        public string TO_Room_Loc { get; set; }
        public string TO_Room_Loc_Code { get; set; }
        public string Orderly_Status { get; set; }
        public string Remarks { get; set; }
        public string Pick_Date { get; set; }
        public string Site { get; set; }
        public string Prio_Stat { get; set; }
        public string Request_Date { get; set; }
        public string Requested_By { get; set; }
        public string Cancel_Date { get; set; }
        public string Cancel_User { get; set; }
        public string Cancel_Reason { get; set; }
        public string Assigned_Date { get; set; }
        public string Assigned { get; set; }
        public string Arrived_Date { get; set; }
        public string Arrived { get; set; }
        public string Hand_off_Date { get; set; }
        public string Hand_off { get; set; }
        public string Two_pat_Date { get; set; }
        public string Two_pat { get; set; }
        public string Transported_Date { get; set; }
        public string Transported { get; set; }
        public string BackToRoom { get; set; }
        public string Arrived_Reason { get; set; }
        public string Handoff_Reason { get; set; }
        public string Twopatient_Reason { get; set; }
        public string Transport_Reason { get; set; }
    }
}
