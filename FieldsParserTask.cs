using System.Collections.Generic;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace TableParser
{
    [TestFixture]
    public class FieldParserTaskTests
    {
        public static void Test(string input, string[] expectedResult)
        {
            var actualResult = FieldsParserTask.ParseLine(input);
            ClassicAssert.AreEqual(expectedResult.Length, actualResult.Count);

            for (var i = 0; i < expectedResult.Length; i++)
            {
                ClassicAssert.AreEqual(expectedResult[i], actualResult[i].Value);
            }
        }

        [TestCase("text", new[] { "text" })]
        [TestCase("hello world", new[] { "hello", "world" })]
        [TestCase("  spaced  text ", new[] { "spaced", "text" })]
        [TestCase("\"quoted text\"", new[] { "quoted text" })]
        [TestCase("'quoted text'", new[] { "quoted text" })]
        [TestCase("word 'in quotes'", new[] { "word", "in quotes" })]
        [TestCase("'complex \"quoted\" text'", new[] { "complex \"quoted\" text" })]
        [TestCase("\"escaped \\\"quote\\\" inside\"", new[] { "escaped \"quote\" inside" })]
        [TestCase("empty", new[] { "empty" })]
        [TestCase("''", new[] { "" })]
        [TestCase("empty quotes", new[] { "empty", "quotes" })]
        [TestCase("a'b'", new[] { "a", "b" })]
        [TestCase("a\tb", new[] { "a", "b" })]
        [TestCase("'a'", new[] { "a" })]
        [TestCase("\"abcd\"", new[] { "abcd" })]
        [TestCase("'a'b", new[] { "a", "b" })]
        [TestCase("'single quoted text'", new[] { "single quoted text" })]
        [TestCase("\"double quoted text\"", new[] { "double quoted text" })]
        [TestCase("no quotes here", new[] { "no", "quotes", "here" })]
        [TestCase("b \"a'\"", new[] { "b", "a'" })]
        [TestCase("mixed 'quoted' and \"unquoted\"", new[] { "mixed", "quoted", "and", "unquoted" })]
        [TestCase(@"""\\""", new[] { "\\" })]
        [TestCase(@" '' ", new[] { "" })]
        [TestCase("'a\\'a\\'a'", new[] { "a'a'a" })]
        [TestCase("'x ", new[] { "x " })]
        [TestCase(" 1 ", new[] { "1" })]
        [TestCase("   ", new string[0])]
        public static void RunTests(string input, string[] expectedOutput)
        {
            Test(input, expectedOutput);
        }
    }

    public class FieldsParserTask
    {
        public static List<Token> ParseLine(string line)
        {
            var tokens = new List<Token>();
            var currentIndex = 0;

            while (currentIndex < line.Length)
            {
                currentIndex = SkipSpaces(line, currentIndex);
                if (currentIndex >= line.Length)
                    break;

                var token = ReadNextToken(line, currentIndex);
                tokens.Add(token);

                currentIndex = token.GetIndexNextToToken();
            }

            return tokens;
        }

        private static int SkipSpaces(string line, int startIndex)
        {
            var index = startIndex;
            while (index < line.Length && char.IsWhiteSpace(line[index]))
            {
                index++;
            }
            return index;
        }

        private static Token ReadNextToken(string line, int startIndex)
        {
            return IsQuote(line[startIndex])
                ? ReadQuotedField(line, startIndex)
                : ReadField(line, startIndex);
        }

        private static bool IsQuote(char character)
        {
            return character == '\'' || character == '\"';
        }

        private static Token ReadField(string line, int startIndex)
        {
            var length = CalculateFieldLength(line, startIndex);
            var value = line.Substring(startIndex, length);
            return new Token(value, startIndex, length);
        }

        private static int CalculateFieldLength(string line, int startIndex)
        {
            var length = 0;
            var currentIndex = startIndex;

            while (currentIndex < line.Length &&
                   !char.IsWhiteSpace(line[currentIndex]) &&
                   !IsQuote(line[currentIndex]))
            {
                length++;
                currentIndex++;
            }

            return length;
        }

        public static Token ReadQuotedField(string line, int startIndex)
        {
            return QuotedFieldTask.ReadQuotedField(line, startIndex);
        }
    }
}
