
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class Store
{
    static string folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "HelpdeskApp"
    );

    static string file = Path.Combine(folder, "tickets.csv");

    public static void Add(string who, string title)
    {
        Directory.CreateDirectory(folder);

        string safeUser = "\"" + who.Replace("\"", "\"\"") + "\"";
        string safeTitle = "\"" + title.Replace("\"", "\"\"") + "\"";

        File.AppendAllText(
            file,
            safeUser + "," + safeTitle + ",OPEN" + Environment.NewLine
        );
    }

    public static void ListAll()
    {
        if (!File.Exists(file))
        {
            Console.WriteLine("No tickets found.");
            return;
        }

        foreach (string line in File.ReadAllLines(file))
        {
            string[] fields = Regex.Split(
                line,
                ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"
            );

            if (fields.Length == 3)
            {
                string user = CleanField(fields[0]);
                string title = CleanField(fields[1]);
                string status = CleanField(fields[2]);

                Console.WriteLine(
                    title + " [" + status + "] by " + user
                );
            }
            else
            {
                Console.WriteLine("Invalid ticket record.");
            }
        }
    }

    static string CleanField(string value)
    {
        value = value.Trim();

        if (value.StartsWith("\"") && value.EndsWith("\""))
        {
            value = value.Substring(1, value.Length - 2);
            value = value.Replace("\"\"", "\"");
        }

        return value;
    }

    public static void ExportReport()
    {
        if (!File.Exists(file))
        {
            Console.WriteLine("No tickets available to export.");
            return;
        }

        string reportFile = Path.Combine(folder, "HelpdeskReport.csv");

        List<string> report = new List<string>();

        report.Add("Username,Ticket Title,Status");

        foreach (string line in File.ReadAllLines(file))
        {
            string[] fields = Regex.Split(
                line,
                ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)"
            );

            if (fields.Length == 3)
            {
                string user = CleanField(fields[0]);
                string title = CleanField(fields[1]);
                string status = CleanField(fields[2]);

                report.Add(
                    "\"" + user.Replace("\"", "\"\"") + "\"," +
                    "\"" + title.Replace("\"", "\"\"") + "\"," +
                    "\"" + status.Replace("\"", "\"\"") + "\""
                );
            }
        }

        File.WriteAllLines(reportFile, report);

        Console.WriteLine("CSV report exported successfully!");
        Console.WriteLine("Saved at: " + reportFile);
    }
}
