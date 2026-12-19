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
            LoadModelsFromDriver();
        }
    }

    /// <summary>
    /// Parsuje aktualnie wybrany plik INF, pozwala wybrać model
    /// i aktualizuje pole Printer Name zgodnie z regułami.
    /// </summary>
    private void LoadModelsFromDriver()
    {
        var driverPath = textBoxDriver.Text.Trim();
        if (string.IsNullOrEmpty(driverPath) || !File.Exists(driverPath))
            return; // brak pliku — nic nie robimy (status pokaże błąd przy Install)

        var models = _infParser.GetPrinterModels(driverPath);
        if (models.Count == 0)
        {
            SetStatus("ERROR: No printer models found in INF file.", isError: true);
            _selectedDriverModel = null;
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
                SetStatus("Model selection cancelled.", isError: false);
                return;
            }
            selectedModel = picker.SelectedModel;
        }

        _selectedDriverModel = selectedModel;

        // Aktualizacja pola Printer Name wg reguł:
        // 1. Checkbox zaznaczony → wpisz model (z zapamiętaniem starej wartości)
        // 2. Checkbox odznaczony, pole puste → wpisz model jako propozycję
        // 3. Checkbox odznaczony, pole niepuste → zostaw (użytkownik już wpisał)
        if (checkBoxUseModelAsName.Checked)
        {
            if (_printerNameBeforeAutoFill == null)
                _printerNameBeforeAutoFill = textBoxPrinterName.Text;
            SetPrinterNameText(selectedModel);
        }
        else if (string.IsNullOrWhiteSpace(textBoxPrinterName.Text))
        {
            SetPrinterNameText(selectedModel);
        }

        SetStatus($"Model selected: {selectedModel}. Driver: {Path.GetFileName(driverPath)}", isError: false);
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

        // 3. Model musi być już wybrany (przez LoadModelsFromDriver)
        if (string.IsNullOrEmpty(_selectedDriverModel))
        {
            SetStatus("ERROR: No driver model selected. Choose an INF file first.", isError: true);
            return;
        }

        // 4. Walidacja nazwy
        var printerName = textBoxPrinterName.Text.Trim();
        if (string.IsNullOrEmpty(printerName))
        {
            SetStatus("ERROR: Printer name is required.", isError: true);
            return;
        }

        // 5. Wszystko OK — na razie tylko status (prawdziwa instalacja w Kroku 3)
        SetStatus($"Validation OK. IP={ip}, Model={_selectedDriverModel}, Name={printerName}, Driver={Path.GetFileName(driverPath)}", isError: false);
    }

    private void checkBoxUseModelAsName_CheckedChanged(object? sender, EventArgs e)
    {
        if (checkBoxUseModelAsName.Checked)
        {
            _printerNameBeforeAutoFill = textBoxPrinterName.Text;

            if (!string.IsNullOrEmpty(_selectedDriverModel))
                SetPrinterNameText(_selectedDriverModel);
        }
        else
        {
            if (_printerNameBeforeAutoFill != null)
                SetPrinterNameText(_printerNameBeforeAutoFill);
            _printerNameBeforeAutoFill = null;
        }
    }

    private void textBoxPrinterName_TextChanged(object? sender, EventArgs e)
    {
        if (_isAutoFilling)
            return;

        if (checkBoxUseModelAsName.Checked)
        {
            checkBoxUseModelAsName.CheckedChanged -= checkBoxUseModelAsName_CheckedChanged;
            checkBoxUseModelAsName.Checked = false;
            checkBoxUseModelAsName.CheckedChanged += checkBoxUseModelAsName_CheckedChanged;
            _printerNameBeforeAutoFill = null;
        }
    }

    /// <summary>
    /// Ustawia tekst pola Printer Name z pominięciem logiki TextChanged
    /// (auto-fill nie powinien odznaczać checkboxa).
    /// </summary>
    private void SetPrinterNameText(string text)
    {
        _isAutoFilling = true;
        try
        {
            textBoxPrinterName.Text = text;
        }
        finally
        {
            _isAutoFilling = false;
        }
    }

    private void SetStatus(string message, bool isError)
    {
        labelStatus.Text = $"Status: {message}";
        labelStatus.ForeColor = isError ? Color.DarkRed : Color.Black;
    }
}