using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CasioScientificCalculator
{
    public partial class MainWindow : Window
    {
        private double memoryValue = 0;
        private bool hasMemory = false;
        private bool degreeMode = true;
        private bool startNewNumber = true;
        private bool secondMode = false;

        public MainWindow()
        {
            InitializeComponent();

            Display.Text = "0";
            UpdateMode();
            UpdateMemory();
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag == null)
                return;

            string key = button.Tag.ToString()!;

            try
            {
                switch (key)
                {
                    case "AC":
                        Display.Text = "0";
                        startNewNumber = true;
                        StatusText.Text = "All cleared";
                        break;

                    case "C":
                        Display.Text = "0";
                        startNewNumber = true;
                        StatusText.Text = "Cleared";
                        break;

                    case "back":
                        if (startNewNumber || Display.Text.Length <= 1)
                            Display.Text = "0";
                        else
                            Display.Text = Display.Text[..^1];

                        startNewNumber = false;
                        break;

                    case "=":
                        Calculate();
                        break;

                    case "sign":
                        if (Display.Text != "0")
                        {
                            Display.Text = Display.Text.StartsWith("-")
                                ? Display.Text[1..]
                                : "-" + Display.Text;
                        }
                        break;

                    case "angle":
                        degreeMode = !degreeMode;
                        UpdateMode();
                        break;

                    case "2nd":
                        secondMode = !secondMode;
                        StatusText.Text = secondMode
                            ? "Inverse functions enabled"
                            : "Normal functions enabled";
                        break;

                    // MEMORY

                    case "MC":
                        memoryValue = 0;
                        hasMemory = false;
                        UpdateMemory();
                        break;

                    case "MR":
                        if (hasMemory)
                            Insert(memoryValue.ToString(
                                "G15", CultureInfo.InvariantCulture));
                        break;

                    case "MS":
                        memoryValue = GetDisplayValue();
                        hasMemory = true;
                        UpdateMemory();
                        break;

                    case "M+":
                        memoryValue += GetDisplayValue();
                        hasMemory = true;
                        UpdateMemory();
                        break;

                    case "M-":
                        memoryValue -= GetDisplayValue();
                        hasMemory = true;
                        UpdateMemory();
                        break;

                    // CONSTANTS

                    case "pi":
                        Insert("pi");
                        break;

                    case "e":
                        Insert("e");
                        break;

                    // SCIENTIFIC FUNCTIONS

                    case "sin(":
                    case "cos(":
                    case "tan(":

                        if (secondMode)
                        {
                            Insert(key switch
                            {
                                "sin(" => "asin(",
                                "cos(" => "acos(",
                                "tan(" => "atan(",
                                _ => key
                            });
                        }
                        else
                        {
                            Insert(key);
                        }

                        break;

                    case "reciprocal":
                        Insert("1/(");
                        break;

                    case "10^(":
                    case "sqrt(":
                    case "abs(":
                    case "exp(":
                    case "log(":
                    case "ln(":
                    case "(":
                    case ")":
                    case "^":
                    case "^2":
                    case "!":
                    case "%":
                        Insert(key);
                        break;

                    case "mod":
                        Insert(" mod ");
                        break;

                    case "tax+":
                    case "tax-":
                        StatusText.Text =
                            "Tax rate function is not configured.";
                        break;

                    case "hms":
                        StatusText.Text =
                            "H/M/S conversion is not configured.";
                        break;

                    default:
                        if (key.Length == 1 &&
                            (char.IsDigit(key[0]) || key == "."))
                        {
                            Insert(key);
                        }
                        else if (key == "+" || key == "-" ||
                                 key == "*" || key == "/")
                        {
                            Insert(key);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        // INPUT HANDLING

        private void Insert(string value)
        {
            bool isDigit = value.Length == 1 &&
                           char.IsDigit(value[0]);

            bool isDecimal = value == ".";

            bool isFunction = value.EndsWith("(") ||
                              value == "pi" ||
                              value == "e";

            if (startNewNumber)
            {
                if (isDigit || isDecimal)
                {
                    Display.Text = isDecimal ? "0." : value;
                }
                else if (isFunction)
                {
                    Display.Text = value;
                }
                else
                {
                    Display.Text = "0" + value;
                }
            }
            else if (Display.Text == "0" && isDigit)
            {
                Display.Text = value;
            }
            else
            {
                Display.Text += value;
            }

            startNewNumber = false;
            StatusText.Text = "Ready";
        }

        // CALCULATION

        private void Calculate()
        {
            string expression = Display.Text;

            ExpressionParser parser =
                new ExpressionParser(expression, degreeMode);

            double result = parser.Parse();

            if (double.IsNaN(result) ||
                double.IsInfinity(result))
            {
                throw new ArithmeticException("Math error");
            }

            Display.Text = result.ToString(
                "G12", CultureInfo.InvariantCulture);

            StatusText.Text = expression + " =";
            startNewNumber = true;
        }

        private double GetDisplayValue()
        {
            ExpressionParser parser =
                new ExpressionParser(Display.Text, degreeMode);

            return parser.Parse();
        }

        // DISPLAY MODE

        private void UpdateMode()
        {
            ModeText.Text =
                (degreeMode ? "DEG" : "RAD") +
                "   SCIENTIFIC";
        }

        // MEMORY INDICATOR

        private void UpdateMemory()
        {
            MemoryText.Text = hasMemory ? "M" : "";
        }

        // ERROR MESSAGE

        private void ShowError(Exception ex)
        {
            StatusText.Text = ex.Message;
            Display.Text = "Error";
            startNewNumber = true;
        }

        // KEYBOARD SUPPORT

        private void Window_PreviewKeyDown(
            object sender, KeyEventArgs e)
        {
            string? key = e.Key switch
            {
                Key.D0 or Key.NumPad0 => "0",
                Key.D1 or Key.NumPad1 => "1",
                Key.D2 or Key.NumPad2 => "2",
                Key.D3 or Key.NumPad3 => "3",
                Key.D4 or Key.NumPad4 => "4",
                Key.D5 or Key.NumPad5 => "5",
                Key.D6 or Key.NumPad6 => "6",
                Key.D7 or Key.NumPad7 => "7",
                Key.D8 or Key.NumPad8 => "8",
                Key.D9 or Key.NumPad9 => "9",

                Key.Add => "+",
                Key.Subtract => "-",
                Key.Multiply => "*",
                Key.Divide => "/",

                Key.Decimal or Key.OemPeriod => ".",
                Key.Enter => "=",
                Key.Back => "back",
                Key.Escape => "AC",

                Key.OemPlus => "+",
                Key.OemMinus => "-",

                _ => null
            };

            if (key == null)
                return;

            e.Handled = true;

            try
            {
                switch (key)
                {
                    case "=":
                        Calculate();
                        break;

                    case "back":
                        if (Display.Text.Length > 1)
                            Display.Text = Display.Text[..^1];
                        else
                            Display.Text = "0";
                        break;

                    case "AC":
                        Display.Text = "0";
                        startNewNumber = true;
                        break;

                    default:
                        Insert(key);
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
    }

    // ==========================================
    // SCIENTIFIC EXPRESSION PARSER
    // ==========================================

    public class ExpressionParser
    {
        private readonly string text;
        private readonly bool degreeMode;
        private int position;

        public ExpressionParser(
            string expression,
            bool useDegrees)
        {
            text = expression
                .Replace("×", "*")
                .Replace("÷", "/")
                .Replace("−", "-");

            degreeMode = useDegrees;
        }

        public double Parse()
        {
            double result = ParseExpression();

            SkipSpaces();

            if (position < text.Length)
                throw new FormatException(
                    "Unexpected character: " + text[position]);

            return result;
        }

        // ADDITION AND SUBTRACTION

        private double ParseExpression()
        {
            double value = ParseTerm();

            while (true)
            {
                SkipSpaces();

                if (Match('+'))
                    value += ParseTerm();

                else if (Match('-'))
                    value -= ParseTerm();

                else
                    return value;
            }
        }

        // MULTIPLICATION AND DIVISION

        private double ParseTerm()
        {
            double value = ParsePower();

            while (true)
            {
                SkipSpaces();

                if (Match('*'))
                    value *= ParsePower();

                else if (Match('/'))
                {
                    double divisor = ParsePower();

                    if (divisor == 0)
                        throw new DivideByZeroException(
                            "Cannot divide by zero");

                    value /= divisor;
                }
                else if (MatchWord("mod"))
                {
                    double divisor = ParsePower();

                    if (divisor == 0)
                        throw new DivideByZeroException(
                            "Cannot mod by zero");

                    value %= divisor;
                }
                else
                    return value;
            }
        }

        // POWER

        private double ParsePower()
        {
            double value = ParseUnary();

            SkipSpaces();

            if (Match('^'))
                value = Math.Pow(value, ParsePower());

            return value;
        }

        // POSITIVE AND NEGATIVE

        private double ParseUnary()
        {
            SkipSpaces();

            if (Match('+'))
                return ParseUnary();

            if (Match('-'))
                return -ParseUnary();

            return ParsePostfix();
        }

        // FACTORIAL AND PERCENTAGE

        private double ParsePostfix()
        {
            double value = ParsePrimary();

            while (true)
            {
                SkipSpaces();

                if (Match('!'))
                    value = Factorial(value);

                else if (Match('%'))
                    value /= 100.0;

                else
                    return value;
            }
        }

        // NUMBERS AND FUNCTIONS

        private double ParsePrimary()
        {
            SkipSpaces();

            // Parentheses

            if (Match('('))
            {
                double value = ParseExpression();

                SkipSpaces();

                if (!Match(')'))
                    throw new FormatException(
                        "Missing closing parenthesis");

                return value;
            }

            // Numbers

            if (position < text.Length &&
                (char.IsDigit(text[position]) ||
                 text[position] == '.'))
            {
                return ParseNumber();
            }

            // Function names

            string name = ParseIdentifier().ToLowerInvariant();

            if (name == "pi")
                return Math.PI;

            if (name == "e")
                return Math.E;

            if (name.Length == 0)
                throw new FormatException("Invalid expression");

            SkipSpaces();

            if (!Match('('))
                throw new FormatException(
                    "Function needs parentheses");

            double x = ParseExpression();

            SkipSpaces();

            if (!Match(')'))
                throw new FormatException(
                    "Missing closing parenthesis");

            double angle = degreeMode
                ? x * Math.PI / 180.0
                : x;

            return name switch
            {
                "sqrt" => Math.Sqrt(x),
                "abs" => Math.Abs(x),
                "exp" => Math.Exp(x),
                "log" => Math.Log10(x),
                "ln" => Math.Log(x),

                "sin" => Math.Sin(angle),
                "cos" => Math.Cos(angle),
                "tan" => Math.Tan(angle),

                "asin" => ConvertAngle(Math.Asin(x)),
                "acos" => ConvertAngle(Math.Acos(x)),
                "atan" => ConvertAngle(Math.Atan(x)),

                _ => throw new FormatException(
                    "Unknown function: " + name)
            };
        }

        // ANGLE CONVERSION

        private double ConvertAngle(double radians)
        {
            return degreeMode
                ? radians * 180.0 / Math.PI
                : radians;
        }

        // NUMBER PARSING

        private double ParseNumber()
        {
            int start = position;

            bool hasExponent = false;

            while (position < text.Length)
            {
                char c = text[position];

                if (char.IsDigit(c) || c == '.')
                {
                    position++;
                }
                else if ((c == 'e' || c == 'E') &&
                         !hasExponent)
                {
                    hasExponent = true;
                    position++;

                    if (position < text.Length &&
                        (text[position] == '+' ||
                         text[position] == '-'))
                    {
                        position++;
                    }
                }
                else
                {
                    break;
                }
            }

            string number = text[start..position];

            if (!double.TryParse(
                number,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double result))
            {
                throw new FormatException("Invalid number");
            }

            return result;
        }

        // FUNCTION NAME

        private string ParseIdentifier()
        {
            SkipSpaces();

            int start = position;

            while (position < text.Length &&
                   char.IsLetter(text[position]))
            {
                position++;
            }

            return text[start..position];
        }

        // CHARACTER CHECK

        private bool Match(char c)
        {
            if (position < text.Length &&
                text[position] == c)
            {
                position++;
                return true;
            }

            return false;
        }

        // WORD CHECK

        private bool MatchWord(string word)
        {
            SkipSpaces();

            if (position + word.Length > text.Length)
                return false;

            if (string.Compare(
                text,
                position,
                word,
                0,
                word.Length,
                true,
                CultureInfo.InvariantCulture) != 0)
            {
                return false;
            }

            position += word.Length;
            return true;
        }

        // IGNORE SPACES

        private void SkipSpaces()
        {
            while (position < text.Length &&
                   char.IsWhiteSpace(text[position]))
            {
                position++;
            }
        }

        // FACTORIAL

        private double Factorial(double value)
        {
            if (value < 0 ||
                value != Math.Floor(value) ||
                value > 170)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Factorial requires an integer from 0 to 170");
            }

            double result = 1;

            for (int i = 2; i <= (int)value; i++)
                result *= i;

            return result;
        }
    }
}

