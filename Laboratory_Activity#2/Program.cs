using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LexicalSyntaxAnalyzer
{
    /// <summary>
    /// Represents a lexeme and its corresponding token type.
    /// </summary>
    class Token
    {
        /// <summary>
        /// Stores the actual text found in the input.
        /// </summary>
        public string Lexeme { get; set; }

        /// <summary>
        /// Stores the classification of the lexeme.
        /// </summary>
        public string TokenType { get; set; }

        /// <summary>
        /// Initializes a new Token object.
        /// </summary>
        /// <param name="lexeme">The input text or lexeme.</param>
        /// <param name="tokenType">The token classification.</param>
        public Token(string lexeme, string tokenType)
        {
            Lexeme = lexeme;
            TokenType = tokenType;
        }
    }

    /// <summary>
    /// Performs lexical analysis.
    /// It identifies lexemes and classifies them into tokens.
    /// </summary>
    class LexicalAnalyzer
    {
        /// <summary>
        /// Analyzes the given input and identifies its tokens.
        /// </summary>
        /// <param name="input">The declaration or expression to analyze.</param>
        /// <returns>A list containing the identified tokens.</returns>
        public List<Token> Analyze(string input)
        {
            List<Token> tokens = new List<Token>();

            /*
             * Regular expression used to identify:
             * Keywords
             * Identifiers
             * Numbers
             * Operators
             * Delimiters
             */
            string pattern =
                @"(?<Keyword>\b(int|float|double|string|char|bool)\b)" +
                @"|(?<Identifier>\b[a-zA-Z_][a-zA-Z0-9_]*\b)" +
                @"|(?<Number>\b\d+(\.\d+)?\b)" +
                @"|(?<Operator>[+\-*/%=])" +
                @"|(?<Delimiter>[;,()])";

            MatchCollection matches = Regex.Matches(input, pattern);

            foreach (Match match in matches)
            {
                if (match.Groups["Keyword"].Success)
                {
                    tokens.Add(new Token(match.Value, "Keyword"));
                }
                else if (match.Groups["Identifier"].Success)
                {
                    tokens.Add(new Token(match.Value, "Identifier"));
                }
                else if (match.Groups["Number"].Success)
                {
                    tokens.Add(new Token(match.Value, "Number"));
                }
                else if (match.Groups["Operator"].Success)
                {
                    tokens.Add(new Token(match.Value, "Operator"));
                }
                else if (match.Groups["Delimiter"].Success)
                {
                    tokens.Add(new Token(match.Value, "Delimiter"));
                }
            }

            return tokens;
        }
    }

    /// <summary>
    /// Performs syntax analysis for variable declarations
    /// and arithmetic expressions.
    /// </summary>
    class SyntaxAnalyzer
    {
        /// <summary>
        /// Validates a variable declaration.
        /// </summary>
        /// <param name="input">The variable declaration to validate.</param>
        /// <param name="error">Stores the detected syntax error.</param>
        /// <returns>True if the declaration is valid, otherwise false.</returns>
        public bool ValidateDeclaration(string input, out string error)
        {
            error = "";

            /*
             * Valid declaration format:
             *
             * dataType variableName;
             * dataType variableName = value;
             *
             * Examples:
             * int age;
             * int age = 20;
             * double price = 50.25;
             */
            string pattern =
                @"^(int|float|double|string|char|bool)\s+" +
                @"[a-zA-Z_][a-zA-Z0-9_]*" +
                @"(\s*=\s*[^;]+)?;$";

            if (Regex.IsMatch(input, pattern))
            {
                return true;
            }

            // Check for a missing semicolon.
            if (!input.EndsWith(";"))
            {
                error = "Missing semicolon at the end of the declaration.";
            }

            // Check for an invalid data type.
            else if (!Regex.IsMatch(
                input,
                @"^(int|float|double|string|char|bool)\s+"))
            {
                error = "Invalid or missing data type.";
            }

            // Handle other declaration errors.
            else
            {
                error = "Invalid variable declaration syntax.";
            }

            return false;
        }

        /// <summary>
        /// Validates an arithmetic expression.
        /// </summary>
        /// <param name="input">The expression to validate.</param>
        /// <param name="error">Stores the detected syntax error.</param>
        /// <returns>True if the expression is valid, otherwise false.</returns>
        public bool ValidateExpression(string input, out string error)
        {
            error = "";

            /*
             * Valid expression examples:
             *
             * total = price + quantity;
             * result = a + b * 2;
             * number = 10 + 20;
             */
            string pattern =
                @"^[a-zA-Z_][a-zA-Z0-9_]*" +
                @"(\s*=\s*)?" +
                @"[a-zA-Z0-9_+\-*/%. ]+;$";

            if (!Regex.IsMatch(input, pattern))
            {
                error = "Invalid expression syntax.";
                return false;
            }

            // Check whether the expression ends with a semicolon.
            if (!input.EndsWith(";"))
            {
                error = "Missing semicolon at the end of the expression.";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Main class of the Lexical and Syntax Analyzer program.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Displays the lexemes and their corresponding tokens.
        /// </summary>
        /// <param name="tokens">The list of tokens to display.</param>
        static void DisplayTokens(List<Token> tokens)
        {
            Console.WriteLine();
            Console.WriteLine("LEXEMES AND CORRESPONDING TOKENS");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("{0,-20} {1,-20}", "Lexeme", "Token");
            Console.WriteLine("------------------------------------------");

            foreach (Token token in tokens)
            {
                Console.WriteLine(
                    "{0,-20} {1,-20}",
                    token.Lexeme,
                    token.TokenType
                );
            }

            Console.WriteLine("------------------------------------------");
        }

        /// <summary>
        /// Entry point of the program.
        /// Accepts a declaration or expression from the user,
        /// validates its syntax, and displays its tokens.
        /// </summary>
        static void Main()
        {
            // Create objects for lexical and syntax analysis.
            LexicalAnalyzer lexicalAnalyzer = new LexicalAnalyzer();
            SyntaxAnalyzer syntaxAnalyzer = new SyntaxAnalyzer();

            Console.WriteLine("==========================================");
            Console.WriteLine("       LEXICAL AND SYNTAX ANALYZER");
            Console.WriteLine("==========================================");

            Console.WriteLine();
            Console.WriteLine("Supported data types:");
            Console.WriteLine("int, float, double, string, char, bool");

            Console.WriteLine();
            Console.Write("Enter a declaration or expression: ");

            string input = Console.ReadLine();

            // Check if the user entered an empty input.
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine();
                Console.WriteLine("Error: Input cannot be empty.");
                return;
            }

            input = input.Trim();

            Console.WriteLine();
            Console.WriteLine("INPUT:");
            Console.WriteLine(input);

            bool isValid;
            string error;

            /*
             * Determine whether the input is a declaration
             * by checking if it begins with a supported data type.
             */
            bool isDeclaration = Regex.IsMatch(
                input,
                @"^(int|float|double|string|char|bool)\b"
            );

            if (isDeclaration)
            {
                // Validate the variable declaration.
                isValid = syntaxAnalyzer.ValidateDeclaration(
                    input,
                    out error
                );
            }
            else
            {
                // Validate the arithmetic expression.
                isValid = syntaxAnalyzer.ValidateExpression(
                    input,
                    out error
                );
            }

            Console.WriteLine();
            Console.WriteLine("SYNTAX ANALYSIS");
            Console.WriteLine("------------------------------------------");

            if (isValid)
            {
                Console.WriteLine("Status: VALID");
                Console.WriteLine("No syntax errors detected.");

                // Perform lexical analysis only for valid input.
                List<Token> tokens =
                    lexicalAnalyzer.Analyze(input);

                DisplayTokens(tokens);
            }
            else
            {
                Console.WriteLine("Status: INVALID");
                Console.WriteLine("Syntax Error: " + error);
            }

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Program completed.");
            Console.WriteLine("==========================================");
        }
    }
}