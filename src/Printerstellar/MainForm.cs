using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Printerstellar.Native;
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
        buttonTestCreatePort.Click += buttonTestCreatePort_Click;
        buttonTestListPorts.Click += buttonTestListPorts_Click;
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

    private void LoadModelsFromDriver()
    {
        var driverPath = textBoxDriver.Text.Trim();
        if (string.IsNullOrEmpty(driverPath) || !File.Exists(driverPath))
            return;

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

        if (string.IsNullOrEmpty(_selectedDriverModel))
        {
            SetStatus("ERROR: No driver model selected. Choose an INF file first.", isError: true);
            return;
        }

        var printerName = textBoxPrinterName.Text.Trim();
        if (string.IsNullOrEmpty(printerName))
        {
            SetStatus("ERROR: Printer name is required.", isError: true);
            return;
        }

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

    private void buttonTestCreatePort_Click(object? sender, EventArgs e)
    {
        var portName = "IP_192.168.1.200";
        var ipAddress = "192.168.1.200";

        var defaults = new PrintSpoolerNative.PRINTER_DEFAULTS
        {
            pDatatype = IntPtr.Zero,
            pDevMode = IntPtr.Zero,
            DesiredAccess = PrintSpoolerNative.SERVER_ACCESS_ADMINISTER
        };

        if (!PrintSpoolerNative.OpenPrinter(
                ",XcvMonitor " + PrintSpoolerNative.StandardTcpIpMonitor,
                out var hXcv,
                ref defaults))
        {
            var error = Marshal.GetLastWin32Error();
            SetStatus($"TEST: OpenPrinter FAILED. Error={error} (0x{error:X})", isError: true);
            return;
        }

        try
        {
            var portData = new PrintSpoolerNative.PORT_DATA_1
            {
                sztPortName = portName,
                dwVersion = 1,
                dwProtocol = PrintSpoolerNative.PROTOCOL_RAWTCP_TYPE,
                cbSize = (uint)Marshal.SizeOf<PrintSpoolerNative.PORT_DATA_1>(),
                dwReserved = 0,
                sztHostAddress = ipAddress,
                sztSNMPCommunity = "public",
                dwDoubleSpool = 0,
                sztQueue = "",
                sztIPAddress = ipAddress,
                Reserved = new byte[540],
                dwPortNumber = 9100,
                dwSNMPEnabled = 1,
                dwSNMPDevIndex = 1
            };

            var size = (uint)Marshal.SizeOf<PrintSpoolerNative.PORT_DATA_1>();
            var ptr = Marshal.AllocHGlobal((int)size);
            try
            {
                Marshal.StructureToPtr(portData, ptr, false);

                var ok = PrintSpoolerNative.XcvDataW(
                    hXcv,
                    "AddPort",
                    ptr,
                    size,
                    IntPtr.Zero,
                    0,
                    out _,
                    out var status);

                var error = Marshal.GetLastWin32Error();

                if (ok && status == 0)
                    SetStatus($"TEST: XcvData AddPort OK. Port '{portName}' created.", isError: false);
                else
                    SetStatus($"TEST: XcvData AddPort FAILED. Win32Error={error} (0x{error:X}), XcvStatus={status}", isError: true);
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
        finally
        {
            PrintSpoolerNative.ClosePrinter(hXcv);
        }
    }

    private void buttonTestListPorts_Click(object? sender, EventArgs e)
    {
        PrintSpoolerNative.EnumPorts(null, 1, IntPtr.Zero, 0, out var needed, out _);
        if (needed == 0)
        {
            SetStatus("TEST: EnumPorts returned 0 (no ports?).", isError: true);
            return;
        }

        var buffer = Marshal.AllocHGlobal((int)needed);
        try
        {
            if (!PrintSpoolerNative.EnumPorts(null, 1, buffer, needed, out _, out var count))
            {
                var error = Marshal.GetLastWin32Error();
                SetStatus($"TEST: EnumPorts FAILED. Error={error} (0x{error:X})", isError: true);
                return;
            }

            var names = new List<string>();
            var ptrSize = IntPtr.Size;
            for (var i = 0; i < count; i++)
            {
                var namePtr = Marshal.ReadIntPtr(buffer, i * ptrSize);
                var name = Marshal.PtrToStringUni(namePtr);
                if (!string.IsNullOrEmpty(name))
                    names.Add(name!);
            }

            var hasOurPort = names.Any(n => n.Equals("IP_192.168.1.200", StringComparison.OrdinalIgnoreCase));
            var preview = string.Join(", ", names.Take(5));
            SetStatus($"TEST: {count} ports. Our port: {(hasOurPort ? "FOUND" : "NOT FOUND")}. First: {preview}", isError: !hasOurPort);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        labelStatus.Text = $"Status: {message}";
        labelStatus.ForeColor = isError ? Color.DarkRed : Color.Black;
    }
}