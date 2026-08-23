// This file is part of YamlDotNet - A .NET library for YAML.
// Copyright (c) Antoine Aubry and contributors
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of
// this software and associated documentation files (the "Software"), to deal in
// the Software without restriction, including without limitation the rights to
// use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
// of the Software, and to permit persons to whom the Software is furnished to do
// so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

namespace YamlDotNet.Core
{
    /// <summary>
    /// Classifies characters into the character classes defined by the YAML specification.
    /// These predicates operate on a character value directly, so hot paths can peek a
    /// character once and classify it without going back to the buffer; the offset-based
    /// methods on <see cref="CharacterAnalyzer{TBuffer}"/> delegate here.
    /// </summary>
    internal static class CharacterClasses
    {
        public const char NextLine = '\x85';
        public const char LineSeparator = (char)0x2028;
        public const char ParagraphSeparator = (char)0x2029;

        public static bool IsWhite(char c) => c is ' ' or '\t';

        public static bool IsBreak(char c) => c is '\r' or '\n' or NextLine or LineSeparator or ParagraphSeparator;

        public static bool IsBreakOrZero(char c) => c is '\0' or '\r' or '\n' or NextLine or LineSeparator or ParagraphSeparator;

        public static bool IsWhiteBreakOrZero(char c) => c is ' ' or '\t' or '\0' or '\r' or '\n' or NextLine or LineSeparator or ParagraphSeparator;
    }
}
