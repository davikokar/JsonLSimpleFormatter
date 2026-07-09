using System;

namespace JsonLSimpleFormatter.PluginInfrastructure
{
    /// <summary>Managed facade over Notepad++ window messages.</summary>
    public interface INotepadPPGateway
    {
        void MenuCommand(int cmdID);
        string GetNppVersion();
        string GetPluginConfigPath();
    }

    /// <summary>Managed facade over the active Scintilla editing component.</summary>
    public interface IScintillaGateway
    {
        int GetLength();
        string GetText();
        void SetText(string text);
        string GetSelText();
        bool IsSelectionEmpty();
        void ReplaceSel(string text);
        void BeginUndoAction();
        void EndUndoAction();
        SciEolMode GetEolMode();
    }
}
