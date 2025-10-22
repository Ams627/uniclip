using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
class UnicodeToClipboard
{
    private static Dictionary<string, int> greekLetters = new()
    {
        { "alpha", 0x03B1 },
        { "beta", 0x03B2 },
        { "gamma", 0x03B3 },
        { "delta", 0x03B4 },
        { "epsilon", 0x03B5 },
        { "zeta", 0x03B6 },
        { "eta", 0x03B7 },
        { "theta", 0x03B8 },
        { "iota", 0x03B9 },
        { "kappa", 0x03BA },
        { "lambda", 0x03BB },
        { "mu", 0x03BC },
        { "nu", 0x03BD },
        { "xi", 0x03BE },
        { "omicron", 0x03BF },
        { "pi", 0x03C0 },
        { "rho", 0x03C1 },
        { "sigma", 0x03C3 },
        { "tau", 0x03C4 },
        { "upsilon", 0x03C5 },
        { "phi", 0x03C6 },
        { "chi", 0x03C7 },
        { "psi", 0x03C8 },
        { "omega", 0x03C9 },

        { "ALPHA", 0x0391 },
        { "BETA", 0x0392 },
        { "GAMMA", 0x0393 },
        { "DELTA", 0x0394 },
        { "EPSILON", 0x0395 },
        { "ZETA", 0x0396 },
        { "ETA", 0x0397 },
        { "THETA", 0x0398 },
        { "IOTA", 0x0399 },
        { "KAPPA", 0x039A },
        { "LAMBDA", 0x039B },
        { "MU", 0x039C },
        { "NU", 0x039D },
        { "XI", 0x039E },
        { "OMICRON", 0x039F },
        { "PI", 0x03A0 },
        { "RHO", 0x03A1 },
        { "SIGMA", 0x03A3 },
        { "TAU", 0x03A4 },
        { "UPSILON", 0x03A5 },
        { "PHI", 0x03A6 },
        { "CHI", 0x03A7 },
        { "PSI", 0x03A8 },
        { "OMEGA", 0x03A9 },

        // Superscript digits
        { "0", 0x2070 },
        { "1", 0x00B9 },
        { "2", 0x00B2 },
        { "3", 0x00B3 },
        { "4", 0x2074 },
        { "5", 0x2075 },
        { "6", 0x2076 },
        { "7", 0x2077 },
        { "8", 0x2078 },
        { "9", 0x2079 },
        // Subscript digits
        { "v0", 0x2080 },
        { "v1", 0x2081 },
        { "v2", 0x2082 },
        { "v3", 0x2083 },
        { "v4", 0x2084 },
        { "v5", 0x2085 },
        { "v6", 0x2086 },
        { "v7", 0x2087 },
        { "v8", 0x2088 },
        { "v9", 0x2089 },

        { "cross", 0x274C },
        { "tick", 0x2705 },
    };

    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: Uniclip <hex codes like 263A or \\u1F600 or U+00A0 or a greek-letter name or a single digit for a superscript>");
            return;
        }

        var sb = new StringBuilder();
        foreach (var arg in args)
        {
            string cleaned = arg.Trim();

            // Remove prefixes
            if (cleaned.StartsWith("\\U") || cleaned.StartsWith("\\u"))
                cleaned = cleaned.Substring(2);
            else if (cleaned.StartsWith("U+"))
                cleaned = cleaned.Substring(2);

            if (!int.TryParse(cleaned, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int codePoint))
            {
                if (!greekLetters.TryGetValue(cleaned, out codePoint))
                {
                    Console.WriteLine($"Invalid code point: {arg}");
                    continue;
                }
                else
                {
                    Console.WriteLine($"Added greek: {codePoint:x4}");
                    AddLetter(sb, codePoint);
                }
            }
            else
            {
                if (arg.Length == 1 && char.IsDigit(arg[0]) && greekLetters.TryGetValue(cleaned, out codePoint))
                {
                    AddLetter(sb, codePoint);
                }
                else
                {
                    AddLetter(sb, codePoint);
                }
            }
        }

        string result = sb.ToString();
        if (result.Length > 0)
        {
            ((Action)(() => Clipboard.SetText(result))).RunSta();
            Console.WriteLine($"Copied to clipboard: {result}");
        }
        else
        {
            Console.WriteLine("No valid characters were copied.");
        }
    }

    private static void AddLetter(StringBuilder sb, int codePoint)
    {
        try
        {
            sb.Append(char.ConvertFromUtf32(codePoint));
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.Error.WriteLine($"Code point out of range: U+{codePoint:X}");
        }
    }
}
