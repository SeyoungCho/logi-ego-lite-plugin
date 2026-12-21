namespace Loupedeck.EgoLitePlugin
{
    using System;
    using System.Diagnostics;

    // Hands a request to ego lite through the macOS `open` tool, starting ego lite if needed.

    internal static class EgoLiteLauncher
    {
        private const String OpenToolPath = "/usr/bin/open";

        // Opens a web address in a new tab.
        public static Boolean OpenUrl(Uri url) => Run("-b", EgoLiteApplication.BundleName, url.AbsoluteUri);

        // Opens a new window that uses the given profile directory.
        // `-n` makes `open` pass the arguments on even when ego lite is already running;
        // ego lite then forwards them to the running instance instead of starting a second one.
        public static Boolean OpenProfileWindow(String profileDirectory) =>
            Run("-n", "-b", EgoLiteApplication.BundleName, "--args", $"--profile-directory={profileDirectory}");

        private static Boolean Run(params String[] arguments)
        {
            try
            {
                var startInfo = new ProcessStartInfo(OpenToolPath) { UseShellExecute = false };
                foreach (var argument in arguments)
                {
                    startInfo.ArgumentList.Add(argument);
                }

                using var process = Process.Start(startInfo);
                return process != null;
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Could not start ego lite");
                return false;
            }
        }
    }
}
