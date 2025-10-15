using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace LR3
{
    [StructLayout(LayoutKind.Sequential)]
    internal class MemoryStatus
    {
        private uint dwLength;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvialPhys;
        public ulong TotalPageFile;
        public ulong AvialPageFile;
        public ulong TotalVirtual;
        public ulong AvialVirtual;
        public ulong AvialExtendetVirtual;

        [return: MarshalAs(UnmanagedType.Bool)]
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]

        internal static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatus lpBuffer);


        private static volatile MemoryStatus singleton;
        private static readonly object syncroot = new object();
        public static MemoryStatus CreateInstance()
        {
            if (singleton == null)
                lock (syncroot)
                    if (singleton == null)
                    {
                        singleton = new MemoryStatus();
                        singleton.dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatus));
                        GlobalMemoryStatusEx(singleton);
                    }
            return singleton;
        }

        [SecurityCritical]
        private MemoryStatus()
        {
            dwLength = (uint)Marshal.SizeOf(typeof(MemoryStatus));
            GlobalMemoryStatusEx(this);
        }
    }
}
