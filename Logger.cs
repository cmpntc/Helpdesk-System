
using System;
using System.IO;

class Logger
{
    static string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "HelpdeskApp"
    );

    static string logFile = Path.Combine(folder, "activity.log");

    public static void Write(string message)
    {
        Directory.CreateDirectory(folder);

        string entry = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                       + " - " + message;

        File.AppendAllText(
            logFile,
            entry + Environment.NewLine
        );
    }
}
