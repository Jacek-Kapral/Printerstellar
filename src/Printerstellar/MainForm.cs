using System.Net;
using System.Net.Sockets;

namespace Printerstellar;

public partial class MainForm : Form
{
    private string? _selectedDriverModel;

    public MainForm()
    {
        InitializeComponent();
        buttonBrowse.Click += buttonBrowse_Click;
        buttonInstall.Click += buttonInstall_Click;
        checkBoxUseModelAsName.CheckedChanged += checkBoxUseModelAsName_CheckedChanged;
    }

    private void buttonBrowse_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select driver INF file",
            Filter = "INF files (*.inf)|*.inf|All files (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            textBoxDriver.Text = dialog.FileName;
        }
    }

    private void buttonInstall_Click(object? sender, EventArgs e)
    {
        var ipText = textBoxIp.Text.Trim();
        if (!IPAddress.TryParse(ipText, out var ip) ||
            ip.AddressFamily != AddressFamily.InterNetwork)
        {
            SetStatus("ERROR: Invalid IPv4 address.", isError: true);
            return;
        }

        var driverPath = textBoxDriver.Text.Trim();
        if (string.IsNullOrEmpty(driverPath) || !File.Exists(driverPath))
        {
            SetStatus("ERROR: Driver INF file not found.", isError: true);
            return;
        }

        var printerName = textBoxPrinterName.Text.Trim();
        if (string.IsNullOrEmpty(printerName) && !checkBoxUseModelAsName.Checked)
        {
            SetStatus("ERROR: Printer name is required.", isError: true);
            return;
        }

        SetStatus($"Validation OK. IP={ip}, Driver={Path.GetFileName(driverPath)}", isError: false);
    }

    private void checkBoxUseModelAsName_CheckedChanged(object? sender, EventArgs e)
    {
        // Logika przyjdzie z parserem INF — na razie no-op
    }

    private void SetStatus(string message, bool isError)
    {
        labelStatus.Text = $"Status: {message}";
        labelStatus.ForeColor = isError ? Color.DarkRed : Color.Black;
    }
}