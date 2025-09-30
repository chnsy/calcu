namespace calcu
{
    public partial class MainPage : ContentPage
    {
        private string currentInput = "";

        public MainPage()
        {
            InitializeComponent();
        }
        private void UpdateDisplay()
        {
            expressionLabel.Text = currentInput;

            if (!string.IsNullOrEmpty(currentInput))
            {
                try
                {
                    var result = EvaluateExpression(currentInput);
                    resultLabel.Text = result.ToString("0.######");
                }
                catch
                {
                    resultLabel.Text = "0";
                }
            }
            else
            {
                resultLabel.Text = "0";
            }
        }

        // Simple expression evaluator
        private double EvaluateExpression(string expression)
        {
            expression = expression.Replace("×", "*").Replace("÷", "/").Replace("−", "-");

            // Handle percentage
            expression = System.Text.RegularExpressions.Regex.Replace(expression, @"(\d+(?:\.\d+)?)%",
                m => (double.Parse(m.Groups[1].Value) / 100).ToString());

            return Evaluate(expression);
        }

        private double Evaluate(string expression)
        {
            // Simple recursive descent parser
            int pos = 0;
            return ParseExpression(expression, ref pos);
        }

        private double ParseExpression(string expr, ref int pos)
        {
            double result = ParseTerm(expr, ref pos);

            while (pos < expr.Length)
            {
                char op = expr[pos];
                if (op != '+' && op != '-') break;
                pos++;
                double term = ParseTerm(expr, ref pos);
                result = op == '+' ? result + term : result - term;
            }

            return result;
        }

        private double ParseTerm(string expr, ref int pos)
        {
            double result = ParseFactor(expr, ref pos);

            while (pos < expr.Length)
            {
                char op = expr[pos];
                if (op != '*' && op != '/') break;
                pos++;
                double factor = ParseFactor(expr, ref pos);
                result = op == '*' ? result * factor : result / factor;
            }

            return result;
        }

        private double ParseFactor(string expr, ref int pos)
        {
            // Skip whitespace
            while (pos < expr.Length && expr[pos] == ' ') pos++;

            // Handle negative numbers
            bool negative = false;
            if (pos < expr.Length && expr[pos] == '-')
            {
                negative = true;
                pos++;
            }

            // Parse number
            int start = pos;
            while (pos < expr.Length && (char.IsDigit(expr[pos]) || expr[pos] == '.'))
                pos++;

            double value = double.Parse(expr.Substring(start, pos - start));
            return negative ? -value : value;
        }

        // Handle number button clicks
        private void OnButtonClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            currentInput += button.Text;
            UpdateDisplay();
        }

        // Handle operator button clicks (+, −, ×, ÷, %)
        private void OnOperatorClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string operatorText = button.Text;

            if (string.IsNullOrEmpty(currentInput))
                return;

            // Prevent duplicate operators
            char lastChar = currentInput[currentInput.Length - 1];
            if ("+-×÷%".Contains(lastChar))
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }

            currentInput += operatorText;
            UpdateDisplay();
        }

        // Handle equals button click
        private void OnEqualsClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentInput))
                return;

            try
            {
                if (HasInvalidExpression(currentInput))
                {
                    resultLabel.Text = "Error";
                    expressionLabel.Text = "";
                    currentInput = "";
                    return;
                }

                var result = EvaluateExpression(currentInput);
                expressionLabel.Text = currentInput + " =";
                resultLabel.Text = result.ToString("0.######");
                currentInput = result.ToString("0.######");
            }
            catch
            {
                resultLabel.Text = "Error";
                expressionLabel.Text = "";
                currentInput = "";
            }
        }

        private bool HasInvalidExpression(string expr)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(expr, @"[+\-×÷%]{2,}"))
                return true;

            if ("+-×÷%".Contains(expr.Last()))
                return true;

            if ("+×÷%".Contains(expr.First()))
                return true;

            if (expr.Contains(" "))
                return true;

            return false;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void ClearAll()
        {
            currentInput = "";
            expressionLabel.Text = "";
            resultLabel.Text = "0";
        }

        private void OnDeleteClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            UpdateDisplay();
        }

        private void OnDecimalClicked(object sender, EventArgs e)
        {
            string[] parts = currentInput.Split('+', '−', '×', '÷', '%');
            string lastPart = parts.LastOrDefault() ?? "";

            if (!lastPart.Contains("."))
            {
                if (string.IsNullOrEmpty(lastPart))
                    currentInput += "0.";
                else
                    currentInput += ".";

                UpdateDisplay();
            }
        }
    }
}