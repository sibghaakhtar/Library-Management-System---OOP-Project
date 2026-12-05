using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace Library_Utility
{
    public static class clsErrorLogger
    {
        // Logs to the Windows Event Log (when allowed) AND to a plain text file,
        // and never throws: a failing logger must not hide the real error or crash the app.
        // Log file: %LocalAppData%\LibraryManagementSystem\errors.log
        public static void LogError(Exception ex)
        {
            if (ex == null)
                return;

            string sourceName = Assembly.GetEntryAssembly()?.GetName().Name ?? "LibraryManagementSystem";

            string errorMessage = $"Exception occurred in: {ex.Source}\n" +
                $"Exception Message: {ex.Message}\n" +
                $"Exception Type: {ex.GetType().Name}\n" +
                $"Stack Trace: {ex.StackTrace}\n" +
                $"Error Location: {ex.TargetSite?.Name}\n";

            Debug.WriteLine(errorMessage);

            try
            {
                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                EventLog.WriteEntry(sourceName, errorMessage, EventLogEntryType.Error);
            }
            catch
            {
                // Event Log needs administrator rights the first time. Ignore, the file log below still works.
            }

            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LibraryManagementSystem");

                Directory.CreateDirectory(folder);

                File.AppendAllText(Path.Combine(folder, "errors.log"),
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {errorMessage}\n----------------------------------------\n");
            }
            catch
            {
                // Nothing else we can do.
            }
        }
    }
}
