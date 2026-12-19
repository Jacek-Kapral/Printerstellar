using System.Net;
using System.Net.Sockets;
using Printerstellar.Services;

namespace Printerstellar;

public partial class MainForm : Form
{
    private string? _selectedDriverModel;
    private string? _printerNameBeforeAutoFill;
    private bool _isAutoFilling;
    private readonly InfParserService _infParser = new();

    public MainForm()
    {
        InitializeComponent();
        buttonBrowse.Click += buttonBrowse_Click;
        buttonInstall.Click += buttonInstall_Click;
        checkBoxUseModelAsName.CheckedChanged += checkBoxUseModelAsName_CheckedChanged;
        textBoxPrinterName.TextChanged += textBoxPrinterName_TextChanged;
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
        // 1. Walidacja IP
        var ipText = textBoxIp.Text.Trim();
        if (!IPAddress.TryParse(ipText, out var ip) ||
            ip.AddressFamily != AddressFamily.InterNetwork)
        {
            SetStatus("ERROR: Invalid IPv4 address.", isError: true);
            return;
        }

        // 2. Walidacja INF
        var driverPath = textBoxDriver.Text.Trim();
        if (string.IsNullOrEmpty(driverPath) || !File.Exists(driverPath))
        {
            SetStatus("ERROR: Driver INF file not found.", isError: true);
            return;
        }

        // 3. Walidacja nazwy
        var printerName = textBoxPrinterName.Text.Trim();
        if (string.IsNullOrEmpty(printerName) && !checkBoxUseModelAsName.Checked)
        {
            SetStatus("ERROR: Printer name is required.", isError: true);
            return;
        }

        // 4. Parsuj INF i wybierz model
        var models = _infParser.GetPrinterModels(driverPath);
        if (models.Count == 0)
        {
            SetStatus("ERROR: No printer models found in INF file.", isError: true);
            return;
        }

        string selectedModel;
        if (models.Count == 1)
        {
            selectedModel = models[0];
        }
        else
        {
            using var picker = new ModelSelectionForm(models);
            if (picker.ShowDialog(this) != DialogResult.OK)
            {
                SetStatus("Cancelled.", isError: false);
                return;
            }
            selectedModel = picker.SelectedModel;
        }

        _selectedDriverModel = selectedModel;

        // 5. Jeśli checkbox zaznaczony — wpisz model jako nazwę drukarki
        if (checkBoxUseModelAsName.Checked)
        {
            // Zapamiętaj tylko raz (żeby nie nadpisać oryginalnej nazwy przy kolejnych wyborach)
            if (_printerNameBeforeAutoFill == null)
                _printerNameBeforeAutoFill = textBoxPrinterName.Text;

            _isAutoFilling = true;
            try
            {
                textBoxPrinterName.Text = selectedModel;
            }
            finally
            {
                _isAutoFilling = false;
            }
        }

        SetStatus($"Validation OK. IP={ip}, Model={selectedModel}, Driver={Path.GetFileName(driverPath)}", isError: false);
    }

    private void checkBoxUseModelAsName_CheckedChanged(object? sender, EventArgs e)
    {
        if (checkBoxUseModelAsName.Checked)
        {
            // Zapamiętaj, co użytkownik miał wpisane, zanim nadpiszemy
            _printerNameBeforeAutoFill = textBoxPrinterName.Text;

            if (!string.IsNullOrEmpty(_selectedDriverModel))
            {
                _isAutoFilling = true;
                try
                {
                    textBoxPrinterName.Text = _selectedDriverModel;
                }
                finally
                {
                    _isAutoFilling = false;
                }
            }
        }
        else
        {
            // Przywróć poprzednią nazwę (jeśli była)
            if (_printerNameBeforeAutoFill != null)
            {
                _isAutoFilling = true;
                try
                {
                    textBoxPrinterName.Text = _printerNameBeforeAutoFill;
                }
                finally
                {
                    _isAutoFilling = false;
                }
            }
            _printerNameBeforeAutoFill = null;
        }
    }

    private void textBoxPrinterName_TextChanged(object? sender, EventArgs e)
    {
        // Jeśli program sam zmienia tekst (auto-fill), ignorujemy
        if (_isAutoFilling)
            return;

        // Jeśli użytkownik ręcznie edytuje nazwę przy zaznaczonym checkboxie,
        // to znaczy, że chce własną nazwę — odznacz checkbox.
        if (checkBoxUseModelAsName.Checked)
        {
            checkBoxUseModelAsName.CheckedChanged -= checkBoxUseModelAsName_CheckedChanged;
            checkBoxUseModelAsName.Checked = false;
            checkBoxUseModelAsName.CheckedChanged += checkBoxUseModelAsName_CheckedChanged;
            _printerNameBeforeAutoFill = null;
        }
    }

    private void SetStatus(string message, bool isError)
    {
        labelStatus.Text = $"Status: {message}";
        labelStatus.ForeColor = isError ? Color.DarkRed : Color.Black;
    }
}