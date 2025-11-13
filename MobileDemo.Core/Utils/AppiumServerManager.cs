using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;

namespace MobileDemo.Core.Utils
{
    public class AppiumServerManager : IDisposable
    {
        private readonly string _appiumServerUrl;
        private Process _appiumProcess;
        private bool _disposed;
        
        private const int StartupTimeoutSeconds = 30;
        private const int StatusCheckIntervalMs = 1000;
        private const int HttpTimeoutSeconds = 3;

        public AppiumServerManager(string serverUrl = "http://127.0.0.1:4723")
        {
            _appiumServerUrl = NormalizeServerUrl(serverUrl);
            Logger.Info($"AppiumServerManager initialized: {_appiumServerUrl}");
        }

        private static string NormalizeServerUrl(string serverUrl)
        {
            var url = serverUrl.TrimEnd('/');
            // Remove /wd/hub suffix for Appium 2.0+
            if (url.EndsWith("/wd/hub"))
            {
                url = url.Substring(0, url.Length - "/wd/hub".Length);
            }
            return url;
        }

        public async Task EnsureServerStartedAsync()
        {
            if (await IsServerRunningAsync())
            {
                Logger.Info("Appium server already running");
                return;
            }

            await StartServerAsync();
        }

        private async Task StartServerAsync()
        {
            Logger.Info("Starting Appium server...");
            
            try
            {
                _appiumProcess = CreateAppiumProcess();
                AttachProcessEventHandlers(_appiumProcess);
                
                if (!_appiumProcess.Start())
                {
                    throw new Exception("Failed to start Appium process");
                }

                _appiumProcess.BeginOutputReadLine();
                _appiumProcess.BeginErrorReadLine();

                await WaitForServerReadyAsync();
                Logger.Info("Appium server started");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to start Appium server");
                await StopServerAsync();
                throw;
            }
        }

        private Process CreateAppiumProcess()
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/c npx appium -a 127.0.0.1 -p 4723 --log-level info --session-override",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            return new Process { StartInfo = startInfo };
        }

        private void AttachProcessEventHandlers(Process process)
        {
            process.OutputDataReceived += (_, e) => 
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Logger.Debug($"[Appium] {e.Data}");
                }
            };
            
            process.ErrorDataReceived += (_, e) => 
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Logger.Error($"[Appium Error] {e.Data}");
                }
            };
        }

        public async Task StopServerAsync()
        {
            if (_appiumProcess == null || _appiumProcess.HasExited)
            {
                return;
            }

            try
            {
                Logger.Info("Stopping Appium server...");
                KillProcess(_appiumProcess);
                await _appiumProcess.WaitForExitAsync();
                await VerifyServerStoppedAsync();
                Logger.Info("Appium server stopped");
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Error stopping Appium server");
                throw;
            }
            finally
            {
                _appiumProcess?.Dispose();
                _appiumProcess = null;
            }
        }

        private void KillProcess(Process process)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (Exception ex)
            {
                Logger.Warning($"Failed to kill process tree: {ex.Message}");
            }
        }

        private async Task VerifyServerStoppedAsync()
        {
            for (int i = 0; i < 10; i++)
            {
                if (!await IsServerRunningAsync())
                {
                    return;
                }
                await Task.Delay(500);
            }
            Logger.Warning("Server might still be running");
        }

        private async Task<bool> IsServerRunningAsync()
        {
            using var httpClient = CreateHttpClient();

            try
            {
                return await CheckServerStatusAsync(httpClient);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private HttpClient CreateHttpClient()
        {
            return new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(HttpTimeoutSeconds)
            };
        }

        private async Task<bool> CheckServerStatusAsync(HttpClient httpClient)
        {
            var statusUrl = $"{_appiumServerUrl}/status";
            var response = await httpClient.GetAsync(statusUrl);
            return response.IsSuccessStatusCode;
        }

        private async Task WaitForServerReadyAsync()
        {
            var timeout = TimeSpan.FromSeconds(StartupTimeoutSeconds);
            var startTime = DateTime.UtcNow;

            Logger.Info($"Waiting for server (timeout: {timeout.TotalSeconds}s)...");

            while (DateTime.UtcNow - startTime < timeout)
            {
                if (await IsServerRunningAsync())
                {
                    var elapsed = (DateTime.UtcNow - startTime).TotalSeconds;
                    Logger.Info($"Server ready after {elapsed:F1}s");
                    return;
                }

                await Task.Delay(StatusCheckIntervalMs);
            }

            throw new TimeoutException($"Server did not start within {timeout.TotalSeconds}s");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                try
                {
                    StopServerAsync().GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    Logger.Error(ex, "Error while disposing Appium server");
                }
                finally
                {
                    _appiumProcess?.Dispose();
                }
            }

            _disposed = true;
        }
    }
}
