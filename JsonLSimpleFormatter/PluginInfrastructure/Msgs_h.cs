using System;
using System.Runtime.InteropServices;

namespace JsonLSimpleFormatter.PluginInfrastructure
{
    /// <summary>
    /// Subset of Notepad++ messages (from <c>Notepad_plus_msgs.h</c>) used by this plugin.
    /// The full list is large; only the values that are actually needed are declared here.
    /// </summary>
    public enum NppMsg : uint
    {
        NPPMSG = 0x400 + 1000,

        NPPM_GETCURRENTSCINTILLA = NPPMSG + 4,
        NPPM_GETCURRENTLANGTYPE = NPPMSG + 5,
        NPPM_SETCURRENTLANGTYPE = NPPMSG + 6,
        NPPM_GETNBOPENFILES = NPPMSG + 7,

        NPPM_GETFULLCURRENTPATH = NPPMSG + 41,
        NPPM_GETCURRENTDIRECTORY = NPPMSG + 42,
        NPPM_GETFILENAME = NPPMSG + 43,

        NPPM_MENUCOMMAND = NPPMSG + 48,

        NPPM_GETPLUGINSCONFIGDIR = NPPMSG + 46,

        NPPM_SETMENUITEMCHECK = NPPMSG + 40,

        NPPM_GETNPPVERSION = NPPMSG + 50,

        NPPM_GETNPPDIRECTORY = NPPMSG + 63,
    }

    /// <summary>
    /// Notification codes (from <c>Notepad_plus_msgs.h</c>) delivered through <c>beNotified</c>.
    /// </summary>
    public enum NppNotif : uint
    {
        NPPN_FIRST = 1000,
        NPPN_READY = NPPN_FIRST + 1,
        NPPN_TBMODIFICATION = NPPN_FIRST + 2,
        NPPN_FILEBEFORECLOSE = NPPN_FIRST + 3,
        NPPN_FILEOPENED = NPPN_FIRST + 4,
        NPPN_FILECLOSED = NPPN_FIRST + 5,
        NPPN_FILEBEFOREOPEN = NPPN_FIRST + 6,
        NPPN_FILEBEFORESAVE = NPPN_FIRST + 7,
        NPPN_FILESAVED = NPPN_FIRST + 8,
        NPPN_SHUTDOWN = NPPN_FIRST + 9,
        NPPN_BUFFERACTIVATED = NPPN_FIRST + 10,
        NPPN_LANGCHANGED = NPPN_FIRST + 11,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ScNotificationHeader
    {
        public IntPtr hwndFrom;
        public IntPtr idFrom;
        public uint code;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct ScNotification
    {
        public ScNotificationHeader Header;
        public IntPtr position;
        public int ch;
        public int modifiers;
        public int modificationType;
        public IntPtr text;
        public IntPtr length;
        public IntPtr linesAdded;
        public int message;
        public IntPtr wParam;
        public IntPtr lParam;
        public int line;
        public int foldLevelNow;
        public int foldLevelPrev;
        public int margin;
        public int listType;
        public int x;
        public int y;
        public int token;
        public IntPtr annotationLinesAdded;
        public int updated;
        public int listCompletionMethod;
    }
}
