using System.Data;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace HelpdeskWinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        global::Auth.PrepareUsers();
        Application.Run(new LoginForm());
    }
}

public sealed class LoginForm : Form
{
    private readonly TextBox usernameBox = new();
    private readonly TextBox passwordBox = new();

    public LoginForm()
    {
        Text = "Helpdesk System - Login";
        Size = new Size(420, 330);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label title = new()
        {
            Text = "HELPDESK SYSTEM",
            Font = new Font("Arial", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(85, 35)
        };

        Label userLabel = new() { Text = "Username", Location = new Point(55, 105), AutoSize = true };
        usernameBox.Location = new Point(55, 130);
        usernameBox.Size = new Size(290, 30);

        Label passLabel = new() { Text = "Password", Location = new Point(55, 175), AutoSize = true };
        passwordBox.Location = new Point(55, 200);
        passwordBox.Size = new Size(290, 30);
        passwordBox.UseSystemPasswordChar = true;

        Button loginButton = new() { Text = "LOGIN", Location = new Point(55, 245), Size = new Size(290, 35) };
        loginButton.Click += LoginButton_Click;

        Controls.AddRange(new Control[] { title, userLabel, usernameBox, passLabel, passwordBox, loginButton });
        AcceptButton = loginButton;
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        string username = usernameBox.Text.Trim();
        string password = passwordBox.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Please enter your username and password.", "Required fields",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (global::Auth.Check(username, password))
        {
            global::Logger.Write("Successful login: " + username);
            Hide();
            using (MainForm main = new(username))
                main.ShowDialog();
            Close();
        }
        else
        {
            global::Logger.Write("Failed login attempt: " + username);
            MessageBox.Show("Invalid username or password.", "Login failed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

public sealed class MainForm : Form
{
    private readonly string currentUser;
    private readonly TextBox titleBox = new();
    private readonly ComboBox statusBox = new();
    private readonly DataGridView ticketGrid = new();
    private readonly Label selectedLabel = new();
    private int? selectedTicketId;

    public MainForm(string username)
    {
        currentUser = username;
        Text = "Helpdesk System - Ticket Records";
        Size = new Size(900, 620);
        MinimumSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterScreen;

        Label heading = new()
        {
            Text = "HELPDESK TICKET SYSTEM",
            Font = new Font("Arial", 17, FontStyle.Bold),
            Location = new Point(25, 20),
            AutoSize = true
        };

        Label welcome = new()
        {
            Text = "Logged in as: " + currentUser,
            Location = new Point(28, 60),
            AutoSize = true
        };

        Label titleLabel = new() { Text = "Ticket title", Location = new Point(28, 100), AutoSize = true };
        titleBox.Location = new Point(28, 125);
        titleBox.Size = new Size(490, 28);
        titleBox.MaxLength = 150;

        Label statusLabel = new() { Text = "Status", Location = new Point(540, 100), AutoSize = true };
        statusBox.Location = new Point(540, 125);
        statusBox.Size = new Size(180, 28);
        statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusBox.Items.AddRange(new object[] { "OPEN", "IN PROGRESS", "CLOSED" });
        statusBox.SelectedIndex = 0;

        selectedLabel.Text = "Selected ticket: none";
        selectedLabel.Location = new Point(28, 165);
        selectedLabel.AutoSize = true;

        ticketGrid.Location = new Point(28, 195);
        ticketGrid.Size = new Size(820, 300);
        ticketGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        ticketGrid.ReadOnly = true;
        ticketGrid.AllowUserToAddRows = false;
        ticketGrid.AllowUserToDeleteRows = false;
        ticketGrid.MultiSelect = false;
        ticketGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        ticketGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ticketGrid.SelectionChanged += TicketGrid_SelectionChanged;

        Button addButton = MakeButton("Create Ticket", 28, 515);
        addButton.Click += AddTicket_Click;
        Button updateButton = MakeButton("Update Ticket", 165, 515);
        updateButton.Click += UpdateTicket_Click;
        Button deleteButton = MakeButton("Delete Ticket", 302, 515);
        deleteButton.Click += DeleteTicket_Click;
        Button refreshButton = MakeButton("Refresh", 439, 515);
        refreshButton.Click += (s, e) => LoadTickets();
        Button exportButton = MakeButton("Export CSV", 576, 515);
        exportButton.Click += ExportButton_Click;
        Button logoutButton = MakeButton("Logout", 713, 515);
        logoutButton.Click += (s, e) => Close();

        Controls.AddRange(new Control[]
        {
            heading, welcome, titleLabel, titleBox, statusLabel, statusBox,
            selectedLabel, ticketGrid, addButton, updateButton, deleteButton,
            refreshButton, exportButton, logoutButton
        });

        LoadTickets();
    }

    private static Button MakeButton(string text, int x, int y)
    {
        return new Button { Text = text, Location = new Point(x, y), Size = new Size(125, 35) };
    }

    private void AddTicket_Click(object? sender, EventArgs e)
    {
        if (!ValidateTicketInput(out string title, out string status))
            return;

        try
        {
            if (TicketRepository.Add(currentUser, title, status) == 1)
            {
                global::Logger.Write("Ticket created by " + currentUser + ": " + title);
                ClearFields();
                LoadTickets();
                MessageBox.Show("Ticket created successfully.");
            }
            else
            {
                MessageBox.Show("The ticket was not added. Please try again.");
            }
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void UpdateTicket_Click(object? sender, EventArgs e)
    {
        if (selectedTicketId is null)
        {
            MessageBox.Show("Select a ticket record first.");
            return;
        }

        if (!ValidateTicketInput(out string title, out string status))
            return;

        try
        {
            if (TicketRepository.Update(selectedTicketId.Value, title, status) == 1)
            {
                global::Logger.Write("Ticket updated: ID " + selectedTicketId.Value);
                ClearFields();
                LoadTickets();
                MessageBox.Show("Ticket updated successfully.");
            }
            else
            {
                MessageBox.Show("No matching ticket was updated.");
            }
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void DeleteTicket_Click(object? sender, EventArgs e)
    {
        if (selectedTicketId is null)
        {
            MessageBox.Show("Select a ticket record first.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Delete the selected ticket?", "Confirm delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question
        );

        if (answer != DialogResult.Yes)
            return;

        try
        {
            if (TicketRepository.Delete(selectedTicketId.Value) == 1)
            {
                global::Logger.Write("Ticket deleted: ID " + selectedTicketId.Value);
                ClearFields();
                LoadTickets();
                MessageBox.Show("Ticket deleted successfully.");
            }
            else
            {
                MessageBox.Show("No matching ticket was deleted.");
            }
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private bool ValidateTicketInput(out string title, out string status)
    {
        title = titleBox.Text.Trim();
        status = statusBox.SelectedItem?.ToString() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Please enter a ticket title.");
            titleBox.Focus();
            return false;
        }

        if (title.Length > 150)
        {
            MessageBox.Show("Ticket title must be 150 characters or fewer.");
            titleBox.Focus();
            return false;
        }

        if (status != "OPEN" && status != "IN PROGRESS" && status != "CLOSED")
        {
            MessageBox.Show("Choose a valid ticket status.");
            statusBox.Focus();
            return false;
        }

        return true;
    }

    private void LoadTickets()
    {
        try
        {
            ticketGrid.DataSource = TicketRepository.GetAll();
            ticketGrid.ClearSelection();
            selectedTicketId = null;
            selectedLabel.Text = "Selected ticket: none";
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
    }

    private void TicketGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (ticketGrid.SelectedRows.Count == 0)
            return;

        DataGridViewRow row = ticketGrid.SelectedRows[0];
        if (row.Cells["TicketId"].Value is null)
            return;

        selectedTicketId = Convert.ToInt32(row.Cells["TicketId"].Value);
        titleBox.Text = Convert.ToString(row.Cells["TicketTitle"].Value) ?? "";
        statusBox.SelectedItem = Convert.ToString(row.Cells["Status"].Value) ?? "OPEN";
        selectedLabel.Text = "Selected ticket ID: " + selectedTicketId.Value;
    }

    private void ExportButton_Click(object? sender, EventArgs e)
    {
        try
        {
            string path = TicketRepository.ExportCsv();
            global::Logger.Write("CSV report exported by " + currentUser);
            MessageBox.Show("Report exported successfully:\n\n" + path);
        }
        catch (SqlException)
        {
            ShowDatabaseError();
        }
        catch (IOException)
        {
            MessageBox.Show("The report could not be saved. Close the CSV file if it is open and try again.");
        }
    }

    private void ClearFields()
    {
        titleBox.Clear();
        statusBox.SelectedIndex = 0;
        selectedTicketId = null;
        ticketGrid.ClearSelection();
        selectedLabel.Text = "Selected ticket: none";
    }

    private static void ShowDatabaseError()
    {
        MessageBox.Show(
            "The database could not complete the request. Check that SQL Server LocalDB is installed and that Helpdesk_Setup.sql was executed.",
            "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error
        );
    }
}

public static class TicketRepository
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=HelpdeskDb;Integrated Security=true;TrustServerCertificate=True;";

    public static SqlConnection OpenConnection()
    {
        SqlConnection connection = new(ConnectionString);
        connection.Open();
        return connection;
    }

    public static int Add(string username, string title, string status)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(
            "INSERT INTO dbo.Tickets (Username, TicketTitle, Status) VALUES (@Username, @TicketTitle, @Status);",
            connection
        );
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        command.Parameters.Add("@TicketTitle", SqlDbType.NVarChar, 150).Value = title;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
        return command.ExecuteNonQuery();
    }

    public static int Update(int ticketId, string title, string status)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(
            "UPDATE dbo.Tickets SET TicketTitle = @TicketTitle, Status = @Status WHERE TicketId = @TicketId;",
            connection
        );
        command.Parameters.Add("@TicketTitle", SqlDbType.NVarChar, 150).Value = title;
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = status;
        command.Parameters.Add("@TicketId", SqlDbType.Int).Value = ticketId;
        return command.ExecuteNonQuery();
    }

    public static int Delete(int ticketId)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(
            "DELETE FROM dbo.Tickets WHERE TicketId = @TicketId;",
            connection
        );
        command.Parameters.Add("@TicketId", SqlDbType.Int).Value = ticketId;
        return command.ExecuteNonQuery();
    }

    public static DataTable GetAll()
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new(
            "SELECT TicketId, Username, TicketTitle, Status, CreatedAt FROM dbo.Tickets ORDER BY TicketId DESC;",
            connection
        );
        using SqlDataReader reader = command.ExecuteReader();
        DataTable table = new();
        table.Load(reader);
        return table;
    }

    public static string ExportCsv()
    {
        DataTable table = GetAll();
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "HelpdeskReports"
        );
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, "HelpdeskReport.csv");

        StringBuilder csv = new();
        csv.AppendLine("Ticket ID,Username,Ticket Title,Status,Created At");

        foreach (DataRow row in table.Rows)
        {
            csv.AppendLine(string.Join(",",
                Csv(Convert.ToString(row["TicketId"]) ?? ""),
                Csv(Convert.ToString(row["Username"]) ?? ""),
                Csv(Convert.ToString(row["TicketTitle"]) ?? ""),
                Csv(Convert.ToString(row["Status"]) ?? ""),
                Csv(Convert.ToString(row["CreatedAt"]) ?? "")
            ));
        }

        File.WriteAllText(path, csv.ToString(), Encoding.UTF8);
        return path;
    }

    private static string Csv(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
