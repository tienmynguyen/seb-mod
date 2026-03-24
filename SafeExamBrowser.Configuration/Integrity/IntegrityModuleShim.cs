using SafeExamBrowser.Integrity;

namespace SafeExamBrowser.Configuration.Integrity
{
    // Shim type to satisfy code that expects SafeExamBrowser.Configuration.Integrity.IntegrityModule
    // Delegates to the real IntegrityModule implementation.
    public class IntegrityModule : IIntegrityModule
    {
        private readonly IntegrityModule inner;

        public IntegrityModule(SafeExamBrowser.Configuration.Contracts.AppConfig appConfig, SafeExamBrowser.Logging.Contracts.IModuleLogger logger)
        {
            // Use the existing IntegrityModule implementation from SafeExamBrowser.Integrity
            inner = new IntegrityModule(appConfig, logger);
        }

        public void CacheSession(string configurationKey) => inner.CacheSession(configurationKey);
        public void ClearSession(string configurationKey) => inner.ClearSession(configurationKey);
        public bool IsVirtualMachine(out string manufacturer, out int probability) => inner.IsVirtualMachine(out manufacturer, out probability);
        public bool TryCalculateAppSignatureKey(string connectionToken, string salt, out string appSignatureKey) => inner.TryCalculateAppSignatureKey(connectionToken, salt, out appSignatureKey);
        public bool TryCalculateBrowserExamKey(string configurationKey, string salt, out string browserExamKey) => inner.TryCalculateBrowserExamKey(configurationKey, salt, out browserExamKey);
        public bool TryGenerateVerificatorCode(string payload, out string code) => inner.TryGenerateVerificatorCode(payload, out code);
        public bool TryVerifyCodeSignature(out bool isValid) => inner.TryVerifyCodeSignature(out isValid);
        public bool TryVerifySessionIntegrity(string configurationKey, out bool isValid) => inner.TryVerifySessionIntegrity(configurationKey, out isValid);
    }
}