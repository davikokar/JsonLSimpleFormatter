using System;
using System.Collections.Generic;
using System.Text;

namespace JsonLSimpleFormatter
{
    /// <summary>
    /// Dependency-free JsonL (JSON Lines) formatter.
    ///
    /// The input is parsed as a stream of consecutive JSON records separated by any
    /// amount of whitespace/newlines. Because parsing ignores insignificant whitespace,
    /// both operations round-trip cleanly:
    ///   * <see cref="Beautify"/> pretty-prints each record over multiple indented lines.
    ///   * <see cref="Linearize"/> compacts each record back onto a single line.
    /// </summary>
    internal static class JsonLFormatter
    {
        private const string IndentUnit = "  ";

        /// <summary>Pretty-prints every JSON record. Records are separated by a blank line.</summary>
        public static string Beautify(string input, string eol)
        {
            return Transform(input, eol, pretty: true);
        }

        /// <summary>Compacts every JSON record onto a single line (one record per line).</summary>
        public static string Linearize(string input, string eol)
        {
            return Transform(input, eol, pretty: false);
        }

        private static string Transform(string input, string eol, bool pretty)
        {
            if (string.IsNullOrEmpty(input)) return input ?? string.Empty;

            List<JsonValue> records = new JsonParser(input).ParseRecords();

            var sb = new StringBuilder(input.Length);
            for (int i = 0; i < records.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(eol);
                    // A blank line between records keeps beautified output readable.
                    if (pretty) sb.Append(eol);
                }
                records[i].Write(sb, pretty, 0, eol);
            }
            return sb.ToString();
        }

        #region JSON model

        private abstract class JsonValue
        {
            public abstract void Write(StringBuilder sb, bool pretty, int indent, string eol);

            protected static void AppendIndent(StringBuilder sb, int indent)
            {
                for (int i = 0; i < indent; i++) sb.Append(IndentUnit);
            }
        }

        /// <summary>Number, boolean or null. Stored verbatim to avoid any precision loss.</summary>
        private sealed class JsonLiteral : JsonValue
        {
            private readonly string _raw;
            public JsonLiteral(string raw) { _raw = raw; }
            public override void Write(StringBuilder sb, bool pretty, int indent, string eol) => sb.Append(_raw);
        }

        /// <summary>A JSON string, stored with its surrounding quotes and original escapes.</summary>
        private sealed class JsonString : JsonValue
        {
            private readonly string _raw;
            public JsonString(string raw) { _raw = raw; }
            public string Raw => _raw;
            public override void Write(StringBuilder sb, bool pretty, int indent, string eol) => sb.Append(_raw);
        }

        private sealed class JsonArray : JsonValue
        {
            public readonly List<JsonValue> Items = new List<JsonValue>();

            public override void Write(StringBuilder sb, bool pretty, int indent, string eol)
            {
                if (Items.Count == 0) { sb.Append("[]"); return; }

                if (!pretty)
                {
                    sb.Append('[');
                    for (int i = 0; i < Items.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        Items[i].Write(sb, false, 0, eol);
                    }
                    sb.Append(']');
                    return;
                }

                sb.Append('[').Append(eol);
                for (int i = 0; i < Items.Count; i++)
                {
                    AppendIndent(sb, indent + 1);
                    Items[i].Write(sb, true, indent + 1, eol);
                    if (i < Items.Count - 1) sb.Append(',');
                    sb.Append(eol);
                }
                AppendIndent(sb, indent);
                sb.Append(']');
            }
        }

        private sealed class JsonObject : JsonValue
        {
            public readonly List<KeyValuePair<JsonString, JsonValue>> Members =
                new List<KeyValuePair<JsonString, JsonValue>>();

            public override void Write(StringBuilder sb, bool pretty, int indent, string eol)
            {
                if (Members.Count == 0) { sb.Append("{}"); return; }

                if (!pretty)
                {
                    sb.Append('{');
                    for (int i = 0; i < Members.Count; i++)
                    {
                        if (i > 0) sb.Append(',');
                        sb.Append(Members[i].Key.Raw).Append(':');
                        Members[i].Value.Write(sb, false, 0, eol);
                    }
                    sb.Append('}');
                    return;
                }

                sb.Append('{').Append(eol);
                for (int i = 0; i < Members.Count; i++)
                {
                    AppendIndent(sb, indent + 1);
                    sb.Append(Members[i].Key.Raw).Append(": ");
                    Members[i].Value.Write(sb, true, indent + 1, eol);
                    if (i < Members.Count - 1) sb.Append(',');
                    sb.Append(eol);
                }
                AppendIndent(sb, indent);
                sb.Append('}');
            }
        }

        #endregion

        #region Parser

        /// <summary>Recursive-descent parser for a stream of whitespace-separated JSON values.</summary>
        private sealed class JsonParser
        {
            private readonly string _s;
            private int _i;

            public JsonParser(string s) { _s = s; }

            public List<JsonValue> ParseRecords()
            {
                var records = new List<JsonValue>();
                SkipWhitespace();
                while (_i < _s.Length)
                {
                    records.Add(ParseValue());
                    SkipWhitespace();
                }
                return records;
            }

            private JsonValue ParseValue()
            {
                SkipWhitespace();
                if (_i >= _s.Length) throw Error("Unexpected end of input");

                char c = _s[_i];
                switch (c)
                {
                    case '{': return ParseObject();
                    case '[': return ParseArray();
                    case '"': return new JsonString(ParseStringToken());
                    default: return ParseLiteral();
                }
            }

            private JsonObject ParseObject()
            {
                var obj = new JsonObject();
                Expect('{');
                SkipWhitespace();
                if (Peek() == '}') { _i++; return obj; }

                while (true)
                {
                    SkipWhitespace();
                    if (Peek() != '"') throw Error("Expected property name in double quotes");
                    var key = new JsonString(ParseStringToken());
                    SkipWhitespace();
                    Expect(':');
                    JsonValue value = ParseValue();
                    obj.Members.Add(new KeyValuePair<JsonString, JsonValue>(key, value));

                    SkipWhitespace();
                    char c = Peek();
                    if (c == ',') { _i++; continue; }
                    if (c == '}') { _i++; break; }
                    throw Error("Expected ',' or '}' in object");
                }
                return obj;
            }

            private JsonArray ParseArray()
            {
                var arr = new JsonArray();
                Expect('[');
                SkipWhitespace();
                if (Peek() == ']') { _i++; return arr; }

                while (true)
                {
                    arr.Items.Add(ParseValue());
                    SkipWhitespace();
                    char c = Peek();
                    if (c == ',') { _i++; continue; }
                    if (c == ']') { _i++; break; }
                    throw Error("Expected ',' or ']' in array");
                }
                return arr;
            }

            /// <summary>Reads a string token including its surrounding quotes, verbatim.</summary>
            private string ParseStringToken()
            {
                int start = _i;
                Expect('"');
                bool escaped = false;
                while (_i < _s.Length)
                {
                    char c = _s[_i++];
                    if (escaped) { escaped = false; continue; }
                    if (c == '\\') { escaped = true; continue; }
                    if (c == '"') return _s.Substring(start, _i - start);
                }
                throw Error("Unterminated string");
            }

            /// <summary>Reads a number, <c>true</c>, <c>false</c> or <c>null</c> verbatim.</summary>
            private JsonLiteral ParseLiteral()
            {
                int start = _i;
                while (_i < _s.Length)
                {
                    char c = _s[_i];
                    if (c == ',' || c == '}' || c == ']' || char.IsWhiteSpace(c)) break;
                    _i++;
                }
                if (_i == start) throw Error("Unexpected character '" + _s[_i] + "'");
                return new JsonLiteral(_s.Substring(start, _i - start));
            }

            private void SkipWhitespace()
            {
                while (_i < _s.Length && char.IsWhiteSpace(_s[_i])) _i++;
            }

            private char Peek() => _i < _s.Length ? _s[_i] : '\0';

            private void Expect(char c)
            {
                if (_i >= _s.Length || _s[_i] != c)
                    throw Error("Expected '" + c + "'");
                _i++;
            }

            private FormatException Error(string message)
            {
                return new FormatException(message + " (at position " + _i + ").");
            }
        }

        #endregion
    }
}
