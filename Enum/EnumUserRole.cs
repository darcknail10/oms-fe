namespace OMS_WASM.Enum
{
    public class EnumUserRole
    {
        public const string USERADMIN = "ORDERLYADMIN";
        public const string USERNORMAL = "ORDERLY";
        //CANNOT BE NULL PRIOUSERS
        public const string PRIOUSERS = "ERM:ECU";
        public const string SIGNALRHUBS = "https://localhost:7270/broadcastHub";


        public const string NOTIF_SIGNALR_ORDERLY_ADMIN = "ORDERLYADMIN";
        public const string NOTIF_SIGNALR_ORDERLY_STAFF = "ORDERLY";

        public const string PRIOUSERSCODE = "LTD-652:LTD-768:LTD-649:LTD-774";

        public const string VERSION_NUMBER = "OMS v3.0.0";
    }
}
