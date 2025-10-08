namespace OMS_WASM.Services
{
    public class OfflineCounter : IOfflineCounter
    {
        public int counter { get; set; }

        public event Action OnChange;

        public void ResetCounter()
        {
            counter = 0;
            OnChange?.Invoke();
        }
    }
}
