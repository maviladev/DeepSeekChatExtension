#nullable enable

namespace DeepSeekChatExtension.Services
{
    public static class ServiceProvider
    {
        private static DeepSeekService? _deepSeekService;

        public static DeepSeekService GetDeepSeekService()
        {
            if (_deepSeekService == null)
            {
                _deepSeekService = new DeepSeekService();
            }
            return _deepSeekService;
        }

        public static void DisposeServices()
        {
            _deepSeekService?.Dispose();
            _deepSeekService = null;
        }
    }
}