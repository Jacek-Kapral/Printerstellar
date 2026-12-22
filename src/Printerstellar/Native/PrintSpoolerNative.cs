using System.Runtime.InteropServices;

namespace Printerstellar.Native;

/// <summary>
/// P/Invoke do winspool.drv — funkcje spoolera wydruku.
/// </summary>
internal static class PrintSpoolerNative
{
    public const string StandardTcpIpMonitor = "Standard TCP/IP Port";

    // Stałe dla XcvData
    public const uint SERVER_ACCESS_ADMINISTER = 0x00000001;
    public const uint PROTOCOL_RAWTCP_TYPE = 1;
    public const uint PROTOCOL_LPR_TYPE = 2;

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool OpenPrinter(
        string pPrinterName,
        out IntPtr phPrinter,
        ref PRINTER_DEFAULTS pDefault);

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool XcvDataW(
        IntPtr hXcv,
        string pszDataName,
        IntPtr pInputData,
        uint cbInputData,
        IntPtr pOutputData,
        uint cbOutputData,
        out uint pcbOutputNeeded,
        out uint pdwStatus);

    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool EnumPorts(
        string? pName,
        uint level,
        IntPtr pPorts,
        uint cbBuf,
        out uint pcbNeeded,
        out uint pcReturned);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PRINTER_DEFAULTS
    {
        public IntPtr pDatatype;
        public IntPtr pDevMode;
        public uint DesiredAccess;
    }

    /// <summary>
    /// Struktura PORT_DATA_1 — dane wejściowe dla XcvData "AddPort".
    /// Layout zgodny z dokumentacją TCPMON Xcv commands.
    /// </summary>
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct PORT_DATA_1
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string sztPortName;
        public uint dwVersion;
        public uint dwProtocol;
        public uint cbSize;
        public uint dwReserved;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 49)]
        public string sztHostAddress;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
        public string sztSNMPCommunity;
        public uint dwDoubleSpool;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
        public string sztQueue;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
        public string sztIPAddress;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 540)]
        public byte[] Reserved;
        public uint dwPortNumber;
        public uint dwSNMPEnabled;
        public uint dwSNMPDevIndex;
    }
}