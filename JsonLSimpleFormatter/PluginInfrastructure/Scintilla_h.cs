namespace JsonLSimpleFormatter.PluginInfrastructure
{
    /// <summary>
    /// Subset of Scintilla messages (from <c>Scintilla.h</c>) used by this plugin.
    /// Values match the public Scintilla API and are stable across versions.
    /// </summary>
    public enum SciMsg : uint
    {
        SCI_GETLENGTH = 2006,
        SCI_GETTEXTLENGTH = 2183,
        SCI_GETTEXT = 2182,
        SCI_SETTEXT = 2181,

        SCI_GETSELTEXT = 2161,
        SCI_GETSELECTIONSTART = 2143,
        SCI_GETSELECTIONEND = 2145,
        SCI_SETSEL = 2160,
        SCI_REPLACESEL = 2170,
        SCI_GETSELECTIONEMPTY = 2650,

        SCI_BEGINUNDOACTION = 2078,
        SCI_ENDUNDOACTION = 2079,

        SCI_GETCODEPAGE = 2137,
        SCI_GETEOLMODE = 2030,
    }

    /// <summary>End of line conventions reported by <c>SCI_GETEOLMODE</c>.</summary>
    public enum SciEolMode
    {
        SC_EOL_CRLF = 0,
        SC_EOL_CR = 1,
        SC_EOL_LF = 2,
    }
}
