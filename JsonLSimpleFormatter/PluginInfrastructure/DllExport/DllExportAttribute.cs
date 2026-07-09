using System;
using System.Runtime.InteropServices;

namespace RGiesecke.DllExport
{
    /// <summary>
    /// The fully qualified type name must be <c>RGiesecke.DllExport.DllExportAttribute</c> in order to work
    /// with the pre-configured task in <c>UnmanagedExports.Repack.Upgrade.targets</c>.
    /// Declaring the attribute locally avoids a runtime dependency being copied to the build output.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    partial class DllExportAttribute : Attribute
    {
        public DllExportAttribute()
        {
        }

        public DllExportAttribute(string exportName)
            : this(exportName, CallingConvention.StdCall)
        {
        }

        public DllExportAttribute(string exportName, CallingConvention callingConvention)
        {
            ExportName = exportName;
            CallingConvention = callingConvention;
        }

        public CallingConvention CallingConvention { get; set; }

        public string ExportName { get; set; }
    }
}
