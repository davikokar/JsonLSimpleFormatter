using System;
using System.Text;

namespace JsonLSimpleFormatter.PluginInfrastructure
{
    /// <summary>
    /// Thin wrapper that sends messages to the main Notepad++ window handle.
    /// </summary>
    public class NotepadPPGateway : INotepadPPGateway
    {
        private const int MAX_PATH = 260;

        private static IntPtr NppHandle
        {
            get { return PluginBase.nppData._nppHandle; }
        }

        public void MenuCommand(int cmdID)
        {
            Win32.SendMessage(NppHandle, (uint)NppMsg.NPPM_MENUCOMMAND, 0, cmdID);
        }

        public string GetNppVersion()
        {
            int version = Win32.SendMessage(NppHandle, (uint)NppMsg.NPPM_GETNPPVERSION, 0, 0).ToInt32();
            int major = version >> 16;
            int minor = version & 0xFFFF;
            return string.Format("{0}.{1}", major, minor);
        }

        public string GetPluginConfigPath()
        {
            var sb = new StringBuilder(MAX_PATH);
            Win32.SendMessage(NppHandle, (uint)NppMsg.NPPM_GETPLUGINSCONFIGDIR, MAX_PATH, sb);
            return sb.ToString();
        }
    }
}
