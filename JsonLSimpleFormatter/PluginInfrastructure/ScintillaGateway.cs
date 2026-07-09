using System;
using System.Runtime.InteropServices;
using System.Text;

namespace JsonLSimpleFormatter.PluginInfrastructure
{
    /// <summary>
    /// Managed wrapper around a Scintilla component. Text is exchanged as UTF-8,
    /// which is the default encoding Notepad++ uses internally.
    /// </summary>
    public class ScintillaGateway : IScintillaGateway
    {
        private readonly IntPtr _scintilla;

        public ScintillaGateway(IntPtr scintilla)
        {
            _scintilla = scintilla;
        }

        private IntPtr Send(SciMsg msg, IntPtr wParam, IntPtr lParam)
        {
            return Win32.SendMessage(_scintilla, (uint)msg, wParam, lParam);
        }

        public int GetLength()
        {
            return Send(SciMsg.SCI_GETLENGTH, IntPtr.Zero, IntPtr.Zero).ToInt32();
        }

        public string GetText()
        {
            int length = GetLength();
            if (length == 0) return string.Empty;

            // +1 for the terminating null that Scintilla writes.
            IntPtr buffer = Marshal.AllocHGlobal(length + 1);
            try
            {
                Send(SciMsg.SCI_GETTEXT, (IntPtr)(length + 1), buffer);
                return PtrToUtf8String(buffer, length);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public void SetText(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
            IntPtr buffer = Marshal.AllocHGlobal(bytes.Length + 1);
            try
            {
                Marshal.Copy(bytes, 0, buffer, bytes.Length);
                Marshal.WriteByte(buffer, bytes.Length, 0);
                Send(SciMsg.SCI_SETTEXT, IntPtr.Zero, buffer);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public bool IsSelectionEmpty()
        {
            return Send(SciMsg.SCI_GETSELECTIONEMPTY, IntPtr.Zero, IntPtr.Zero).ToInt32() != 0;
        }

        public string GetSelText()
        {
            // Passing a null buffer returns the required length (including terminator).
            int length = Send(SciMsg.SCI_GETSELTEXT, IntPtr.Zero, IntPtr.Zero).ToInt32();
            if (length <= 1) return string.Empty;

            IntPtr buffer = Marshal.AllocHGlobal(length);
            try
            {
                Send(SciMsg.SCI_GETSELTEXT, IntPtr.Zero, buffer);
                return PtrToUtf8String(buffer, length - 1);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public void ReplaceSel(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
            IntPtr buffer = Marshal.AllocHGlobal(bytes.Length + 1);
            try
            {
                Marshal.Copy(bytes, 0, buffer, bytes.Length);
                Marshal.WriteByte(buffer, bytes.Length, 0);
                Send(SciMsg.SCI_REPLACESEL, IntPtr.Zero, buffer);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        public void BeginUndoAction()
        {
            Send(SciMsg.SCI_BEGINUNDOACTION, IntPtr.Zero, IntPtr.Zero);
        }

        public void EndUndoAction()
        {
            Send(SciMsg.SCI_ENDUNDOACTION, IntPtr.Zero, IntPtr.Zero);
        }

        public SciEolMode GetEolMode()
        {
            return (SciEolMode)Send(SciMsg.SCI_GETEOLMODE, IntPtr.Zero, IntPtr.Zero).ToInt32();
        }

        private static string PtrToUtf8String(IntPtr ptr, int byteCount)
        {
            byte[] bytes = new byte[byteCount];
            Marshal.Copy(ptr, bytes, 0, byteCount);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
