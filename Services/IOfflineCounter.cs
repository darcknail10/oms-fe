
namespace OMS_WASM.Services
{
    public interface IOfflineCounter
    {
        int counter { get; set; }

        event Action OnChange;

        void ResetCounter();
    }
}