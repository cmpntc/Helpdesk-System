
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HelpdeskWinForms;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        global::Auth.PrepareUsers();

        Application.Run(new LoginForm());
    }
}

public class LoginForm : Form
{
    private TextBox usernameBox = new();
    private TextBox passwordBox = new();

    public LoginForm()
    {
        Text = "Helpdesk System - Login";
        Size = new Size(420, 330);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label title = new Label
        {
            Text = "HELPDESK SYSTEM",
            Font = new Font("Arial", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(85, 35)
        };

        Label userLabel = new Label
        {
            Text = "Username",
            Location = new Point(55, 105),
            AutoSize = true
        };

        usernameBox.Location = new Point(55, 130);
        usernameBox.Size = new Size(290, 30);

        Label passLabel = new Label
        {
            Text = "Password",
            Location = new Point(55, 175),
            AutoSize = true
        };

        passwordBox.Location = new Point(55, 200);
        passwordBox.Size = new Size(290, 30);
        passwordBox.UseSystemPasswordChar = true;

        Button loginButton = new Button
        {
            Text = "LOGIN",
            Location = new Point(55, 245),
            Size = new Size(290, 35)
        };

        loginButton.Click += LoginButton_Click;

        Controls.AddRange(new Control[]
        {
            title, userLabel, usernameBox,
            passLabel, passwordBox, loginButton
        });

        AcceptButton = loginButton;
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        string username = usernameBox.Text.Trim();
        string password = passwordBox.Text;

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Please enter your username and password.");
            return;
        }

        if (global::Auth.Check(username, password))
        {
            global::Logger.Write("Successful login: " + username);

            MessageBox.Show("Login successful!");

            Hide();

            using (MainForm main = new MainForm(username))
            {
                main.ShowDialog();
            }

            Close();
        }
        else
        {
            global::Logger.Write("Failed login attempt: " + username);
            MessageBox.Show("Invalid username or password.");
        }
    }
}

public class MainForm : Form
{
    private readonly string currentUser;
    private TextBox ticketBox = new();
    private ListBox ticketList = new();

    public MainForm(string username)
    {
        currentUser = username;

        Text = "Helpdesk System - Main Menu";
        Size = new Size(650, 500);
        StartPosition = FormStartPosition.CenterScreen;

        Label heading = new Label
        {
            Text = "HELPDESK TICKET SYSTEM",
            Font = new Font("Arial", 17, FontStyle.Bold),
            Location = new Point(25, 20),
            AutoSize = true
        };

        Label welcome = new Label
        {
            Text = "Logged in as: " + currentUser,
            Location = new Point(28, 65),
            AutoSize = true
        };

        Label ticketLabel = new Label
        {
            Text = "Enter ticket title:",
            Location = new Point(28, 105),
            AutoSize = true
        };

        ticketBox.Location = new Point(28, 130);
        ticketBox.Size = new Size(440, 30);

        Button createButton = new Button
        {
            Text = "Create Ticket",
            Location = new Point(480, 128),
            Size = new Size(125, 32)
        };

        createButton.Click += CreateTicket_Click;

        Label listLabel = new Label
        {
            Text = "Ticket Records:",
            Location = new Point(28, 180),
            AutoSize = true
        };

        ticketList.Location = new Point(28, 205);
        ticketList.Size = new Size(577, 180);

        Button refreshButton = new Button
        {
            Text = "Refresh Tickets",
            Location = new Point(28, 405),
            Size = new Size(135, 35)
        };

        refreshButton.Click += (s, e) => LoadTickets();

        Button exportButton = new Button
        {
            Text = "Export CSV",
            Location = new Point(180, 405),
            Size = new Size(135, 35)
        };

        exportButton.Click += ExportButton_Click;

        Button logoutButton = new Button
        {
            Text = "Logout",
            Location = new Point(470, 405),
            Size = new Size(135, 35)
        };

        logoutButton.Click += (s, e) => Close();

        Controls.AddRange(new Control[]
        {
            heading, welcome, ticketLabel, ticketBox,
            createButton, listLabel, ticketList,
            refreshButton, exportButton, logoutButton
        });

        LoadTickets();
    }

    private void CreateTicket_Click(object? sender, EventArgs e)
    {
        string title = ticketBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Please enter a ticket title.");
            return;
        }

        GuiStore.AddTicket(currentUser, title);

        global::Logger.Write(
            "Ticket created by " + currentUser + ": " + title
        );

        ticketBox.Clear();
        LoadTickets();

        MessageBox.Show("Ticket created successfully!");
    }

    private void LoadTickets()
    {
        ticketList.Items.Clear();

        foreach (string ticket in GuiStore.GetTickets())
        {
            ticketList.Items.Add(ticket);
        }
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        string path = GuiStore.ExportTickets();

        global::Logger.Write(
            "CSV report export requested by " + currentUser
        );

        MessageBox.Show(
            "Report exported successfully!\n\n" + path
        );
    }
}

public static class GuiStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData
        ),
        "HelpdeskApp"
    );

    private static readonly string TicketFile =
        Path.Combine(Folder, "tickets.csv");

    private static void Prepare()
    {
        Directory.CreateDirectory(Folder);

        if (!File.Exists(TicketFile))
        {
            string oldFile = Path.Combine(
                Directory.GetCurrentDirectory(),
                "data",
                "tickets.csv"
            );

            if (File.Exists(oldFile))
                File.Copy(oldFile, TicketFile);
            else
                File.WriteAllText(TicketFile, "");
        }
    }

    public static void AddTicket(string username, string title)
    {
        Prepare();

        string line =
            Escape(username) + "," +
            Escape(title) + "," +
            "OPEN";

        File.AppendAllText(
            TicketFile,
            line + Environment.NewLine
        );
    }

    public static List<string> GetTickets()
    {
        Prepare();

        List<string> tickets = new();

        foreach (string line in File.ReadAllLines(TicketFile))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            List<string> fields = ParseCsv(line);

            if (fields.Count >= 3)
            {
                tickets.Add(
                    fields[0] + " | " +
                    fields[1] + " | " +
                    fields[2]
                );
            }
            else
            {
                tickets.Add(line);
            }
        }

        return tickets;
    }

    public static string ExportTickets()
    {
        Prepare();

        string reportPath = Path.Combine(
            Folder,
            "HelpdeskReport.csv"
        );

        StringBuilder report = new StringBuilder();

        report.AppendLine("Username,Ticket Title,Status");

        foreach (string line in File.ReadAllLines(TicketFile))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            List<string> fields = ParseCsv(line);

            if (fields.Count >= 3)
            {
                report.AppendLine(
                    Escape(fields[0]) + "," +
                    Escape(fields[1]) + "," +
                    Escape(fields[2])
                );
            }
        }

        File.WriteAllText(reportPath, report.ToString());

        return reportPath;
    }

    private static string Escape(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static List<string> ParseCsv(string line)
    {
        List<string> fields = new();
        StringBuilder field = new();
        bool insideQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (c == '"')
            {
                if (insideQuotes &&
                    i + 1 < line.Length &&
                    line[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (c == ',' && !insideQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(c);
            }
        }

        fields.Add(field.ToString());

        return fields;
    }
}
