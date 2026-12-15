using System;
using System.IO;
using System.Runtime.InteropServices;

// CleanPDF v1.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/cleanpdf/cleanpdf-sdk-1.0.0.zip
class Program
{
    [DllImport("cleanpdf_ffi", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr cleanpdf_generate_json([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "archival_dossier.json");
        Console.WriteLine("CleanPDF v1.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/cleanpdf/manual.html");
    }
}
