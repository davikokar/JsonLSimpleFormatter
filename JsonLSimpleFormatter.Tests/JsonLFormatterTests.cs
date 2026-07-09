using Xunit;

namespace JsonLSimpleFormatter.Tests
{
    public class JsonLFormatterTests
    {
        private const string Eol = "\n";

        [Fact]
        public void Linearize_CompactsEachRecordToOneLine()
        {
            string input =
                "{ \"id\": 1,  \"name\": \"Alice\" }\n" +
                "{ \"id\": 2 }";

            string result = JsonLFormatter.Linearize(input, Eol);

            Assert.Equal("{\"id\":1,\"name\":\"Alice\"}\n{\"id\":2}", result);
        }

        [Fact]
        public void Linearize_DropsBlankLinesBetweenRecords()
        {
            string input = "{\"a\":1}\n\n\n{\"b\":2}\n";

            string result = JsonLFormatter.Linearize(input, Eol);

            Assert.Equal("{\"a\":1}\n{\"b\":2}", result);
        }

        [Fact]
        public void Beautify_IndentsNestedStructures()
        {
            string input = "{\"id\":1,\"tags\":[\"a\",\"b\"]}";

            string result = JsonLFormatter.Beautify(input, Eol);

            string expected =
                "{\n" +
                "  \"id\": 1,\n" +
                "  \"tags\": [\n" +
                "    \"a\",\n" +
                "    \"b\"\n" +
                "  ]\n" +
                "}";
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Beautify_SeparatesRecordsWithBlankLine()
        {
            string input = "{\"a\":1}\n{\"b\":2}";

            string result = JsonLFormatter.Beautify(input, Eol);

            string expected =
                "{\n  \"a\": 1\n}\n\n{\n  \"b\": 2\n}";
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Beautify_KeepsEmptyContainersInline()
        {
            string input = "{\"a\":{},\"b\":[]}";

            string result = JsonLFormatter.Beautify(input, Eol);

            string expected =
                "{\n  \"a\": {},\n  \"b\": []\n}";
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Linearize_PreservesLiteralsVerbatim()
        {
            string input = "{ \"n\": -1.5e3, \"ok\": true, \"x\": null }";

            string result = JsonLFormatter.Linearize(input, Eol);

            Assert.Equal("{\"n\":-1.5e3,\"ok\":true,\"x\":null}", result);
        }

        [Fact]
        public void Linearize_DoesNotTouchWhitespaceInsideStrings()
        {
            string input = "{ \"text\": \"a, b } c\" }";

            string result = JsonLFormatter.Linearize(input, Eol);

            Assert.Equal("{\"text\":\"a, b } c\"}", result);
        }

        [Fact]
        public void Linearize_HandlesEscapedQuotesInStrings()
        {
            string input = "{ \"q\": \"she said \\\"hi\\\"\" }";

            string result = JsonLFormatter.Linearize(input, Eol);

            Assert.Equal("{\"q\":\"she said \\\"hi\\\"\"}", result);
        }

        [Fact]
        public void BeautifyThenLinearize_RoundTripsToCompactForm()
        {
            string input =
                "{\"id\":1,\"nested\":{\"x\":[1,2,{\"y\":\"z\"}]}}\n" +
                "{\"id\":2,\"list\":[]}";

            string compact = JsonLFormatter.Linearize(input, Eol);
            string beautified = JsonLFormatter.Beautify(input, Eol);
            string roundTripped = JsonLFormatter.Linearize(beautified, Eol);

            Assert.Equal(compact, roundTripped);
        }

        [Fact]
        public void UsesRequestedEndOfLineSequence()
        {
            string input = "{\"a\":1}\n{\"b\":2}";

            string result = JsonLFormatter.Linearize(input, "\r\n");

            Assert.Equal("{\"a\":1}\r\n{\"b\":2}", result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public void EmptyInput_ReturnsEmpty(string input)
        {
            Assert.Equal(input ?? string.Empty, JsonLFormatter.Linearize(input, Eol));
            Assert.Equal(input ?? string.Empty, JsonLFormatter.Beautify(input, Eol));
        }

        [Fact]
        public void InvalidJson_ThrowsFormatException()
        {
            string input = "{\"a\": }";

            Assert.ThrowsAny<System.FormatException>(() => JsonLFormatter.Linearize(input, Eol));
        }
    }
}
