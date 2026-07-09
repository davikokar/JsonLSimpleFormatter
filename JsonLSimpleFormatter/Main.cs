using System;
using System.Windows.Forms;
using JsonLSimpleFormatter.PluginInfrastructure;

namespace JsonLSimpleFormatter
{
    /// <summary>
    /// Entry point for the plugin's behaviour: menu registration and command handlers.
    /// </summary>
    class Main
    {
        internal const string PluginName = "JsonLSimpleFormatter";

        /// <summary>Registers the plugin's menu items. Called once from <c>setInfo</c>.</summary>
        internal static void CommandMenuInit()
        {
            int idx = 0;
            PluginBase.SetCommand(idx++, "Beautify", Beautify,
                new ShortcutKey(true, true, true, PluginInfrastructure.Keys.B));
            PluginBase.SetCommand(idx++, "Linearize", Linearize,
                new ShortcutKey(true, true, true, PluginInfrastructure.Keys.L));
            PluginBase.SetCommand(idx++, "---", null);
            PluginBase.SetCommand(idx++, "About", ShowAbout);
        }

        internal static void PluginCleanUp()
        {
            // Free any resources allocated by the plugin here.
            PluginBase._funcItems.Dispose();
        }

        internal static void OnNotification(ScNotification notification)
        {
            // No notification handling required for this plugin.
        }

        /// <summary>Pretty-prints every JSON record with newlines and indentation.</summary>
        private static void Beautify()
        {
            Apply(JsonLFormatter.Beautify);
        }

        /// <summary>Compacts every JSON record back onto a single line.</summary>
        private static void Linearize()
        {
            Apply(JsonLFormatter.Linearize);
        }

        /// <summary>
        /// Runs <paramref name="transform"/> over the current selection, or the whole
        /// document when nothing is selected, wrapped in a single undo action.
        /// </summary>
        private static void Apply(Func<string, string, string> transform)
        {
            try
            {
                var editor = PluginBase.GetCurrentScintillaGateway();
                string eol = EolString(editor.GetEolMode());
                bool selectionOnly = !editor.IsSelectionEmpty();

                string source = selectionOnly ? editor.GetSelText() : editor.GetText();
                string result = transform(source, eol);

                editor.BeginUndoAction();
                if (selectionOnly)
                    editor.ReplaceSel(result);
                else
                    editor.SetText(result);
                editor.EndUndoAction();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private static void ShowAbout()
        {
            MessageBox.Show(
                PluginName + "\r\n\r\n" +
                "Formats JSON Lines (JsonL) documents by normalising each line to compact JSON.\r\n\r\n" +
                "Author: Davide Seddio (davide.seddio@gmail.com)\r\n\r\n" +
                "Version 1.0.0",
                "About " + PluginName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string EolString(SciEolMode mode)
        {
            switch (mode)
            {
                case SciEolMode.SC_EOL_CR: return "\r";
                case SciEolMode.SC_EOL_LF: return "\n";
                default: return "\r\n";
            }
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show("Could not format the document:\r\n" + ex.Message, PluginName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
