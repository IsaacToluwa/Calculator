using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Calculator.Services
{     
        public interface ICalculationService
        {
            double EvaluateExpression(string expression);
            double Factorial(double n);
            bool IsNumeric(string value);
            string FormatResult(double result);
        }
}
