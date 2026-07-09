using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Calculator.Services
{
        public class CalculationService : ICalculationService
        {
            public double EvaluateExpression(string expression)
            {
                try
                {
                    // Replace display symbols with actual operators
                    expression = expression.Replace("×", "*")
                                         .Replace("÷", "/")
                                         .Replace("−", "-")
                                         .Replace("sin(", "Math.Sin(")
                                         .Replace("cos(", "Math.Cos(")
                                         .Replace("tan(", "Math.Tan(")
                                         .Replace("log10(", "Math.Log10(")
                                         .Replace("log(", "Math.Log(")
                                         .Replace("ln(", "Math.Log(")
                                         .Replace("sqrt(", "Math.Sqrt(")
                                         .Replace("√(", "Math.Sqrt(")
                                         .Replace("factorial(", "Factorial(");

                    // Handle factorial without parentheses
                    if (expression.Contains("!"))
                    {
                        // Handle simple factorial like 5!
                        int index = expression.IndexOf("!");
                        string numberStr = "";
                        for (int i = index - 1; i >= 0; i--)
                        {
                            if (char.IsDigit(expression[i]) || expression[i] == '.')
                                numberStr = expression[i] + numberStr;
                            else
                                break;
                        }
                        if (!string.IsNullOrEmpty(numberStr))
                        {
                            double num = Convert.ToDouble(numberStr);
                            double fact = Factorial(num);
                            expression = expression.Replace(numberStr + "!", fact.ToString());
                        }
                    }

                    // Handle power operator
                    if (expression.Contains("^"))
                    {
                        string[] parts = expression.Split('^');
                        if (parts.Length == 2)
                        {
                            double baseNum = Convert.ToDouble(parts[0]);
                            double exponent = Convert.ToDouble(parts[1]);
                            return Math.Pow(baseNum, exponent);
                        }
                    }

                    // Use DataTable for basic arithmetic
                    DataTable table = new DataTable();
                    table.Columns.Add("result", typeof(double));
                    object result = table.Compute(expression, "");
                    return Convert.ToDouble(result);
                }
                catch (Exception)
                {
                    throw new Exception("Invalid expression");
                }
            }

            public double Factorial(double n)
            {
                if (n < 0) throw new ArgumentException("Factorial of negative number is undefined");
                if (n == 0 || n == 1) return 1;

                double result = 1;
                for (int i = 2; i <= n; i++)
                {
                    result *= i;
                }
                return result;
            }

            public bool IsNumeric(string value)
            {
                double result;
                return double.TryParse(value, out result);
            }

            public string FormatResult(double result)
            {
                if (double.IsInfinity(result) || double.IsNaN(result))
                    return "Error";

                string formatted = result.ToString("0.########");
                return formatted;
            }
        }
}