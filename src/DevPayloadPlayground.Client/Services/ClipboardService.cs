using Microsoft.JSInterop;

namespace DevPayloadPlayground.Client.Services
{
    public sealed class ClipboardService(IJSRuntime jsRuntime)
    {
        public async Task<bool> CopyAsync(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return false;
            try
            {
                return await jsRuntime.InvokeAsync<bool>("payloadPlaygroundInterop.copyText", text);
            }
            catch (JSException)
            {
                return false;
            }
        }
    }
}
