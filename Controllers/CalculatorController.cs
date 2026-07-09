using Calculator.Models;
using Calculator.Services;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace ScientificCalculatorMVC.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly ICalculationService _calculationService;

        public CalculatorController()
        {
            _calculationService = new CalculationService();
        }

        public CalculatorController(ICalculationService calculationService)
        {
            _calculationService = calculationService;
        }

        // GET: Calculator
        public ActionResult Index()
        {
            var model = new CalculatorModel();

            if (Session["History"] != null)
                model.History = (List<string>)Session["History"];

            if (Session["MemoryValue"] != null)
                model.MemoryValue = (double)Session["MemoryValue"];

            if (Session["HasMemory"] != null)
                model.HasMemory = (bool)Session["HasMemory"];

            return View(model);
        }

        [HttpPost]
        public ActionResult Calculate(string button, string expression, string result)
        {
            var model = new CalculatorModel();

            // Restore session data
            if (Session["History"] != null)
                model.History = (List<string>)Session["History"];
            else
                model.History = new List<string>();

            if (Session["MemoryValue"] != null)
                model.MemoryValue = (double)Session["MemoryValue"];
            else
                model.MemoryValue = 0;

            if (Session["HasMemory"] != null)
                model.HasMemory = (bool)Session["HasMemory"];
            else
                model.HasMemory = false;

            model.Expression = expression ?? "";
            model.Result = result ?? "";

            // Handle different button types
            if (string.IsNullOrEmpty(button))
                return Json(model);

            switch (button)
            {
                case "C":
                    model.Expression = "";
                    model.Result = "";
                    break;

                case "Backspace":
                    if (model.Expression.Length > 0)
                        model.Expression = model.Expression.Substring(0, model.Expression.Length - 1);
                    break;

                case "=":
                    try
                    {
                        if (!string.IsNullOrEmpty(model.Expression))
                        {
                            double evalResult = _calculationService.EvaluateExpression(model.Expression);
                            string resultString = _calculationService.FormatResult(evalResult);

                            // Add to history
                            model.History.Add($"{model.Expression} = {resultString}");
                            model.Expression = resultString;
                            model.Result = resultString;

                            // Save history to session
                            Session["History"] = model.History;
                        }
                    }
                    catch (Exception)
                    {
                        model.Result = "Error";
                    }
                    break;

                // Memory functions
                case "MC":
                    model.MemoryValue = 0;
                    model.HasMemory = false;
                    Session["MemoryValue"] = model.MemoryValue;
                    Session["HasMemory"] = model.HasMemory;
                    break;

                case "MR":
                    if (model.HasMemory)
                        model.Expression = model.MemoryValue.ToString();
                    break;

                case "M+":
                    if (!string.IsNullOrEmpty(model.Result) && model.Result != "Error")
                    {
                        double currentValue = Convert.ToDouble(model.Result);
                        model.MemoryValue += currentValue;
                        model.HasMemory = true;
                        Session["MemoryValue"] = model.MemoryValue;
                        Session["HasMemory"] = model.HasMemory;
                    }
                    break;

                case "M-":
                    if (!string.IsNullOrEmpty(model.Result) && model.Result != "Error")
                    {
                        double currentValue = Convert.ToDouble(model.Result);
                        model.MemoryValue -= currentValue;
                        model.HasMemory = true;
                        Session["MemoryValue"] = model.MemoryValue;
                        Session["HasMemory"] = model.HasMemory;
                    }
                    break;

                // Scientific functions
                case "sin":
                case "cos":
                case "tan":
                case "log":
                case "ln":
                case "sqrt":
                case "factorial":
                    model.Expression = $"{button}({model.Expression})";
                    break;

                // Constants
                case "pi":
                    model.Expression += Math.PI.ToString("0.000000");
                    break;

                case "e":
                    model.Expression += Math.E.ToString("0.000000");
                    break;

                case "power":
                    model.Expression += "^";
                    break;

                // Operators
                case "+":
                case "-":
                case "*":
                case "/":
                    model.Expression += $" {button} ";
                    break;

                // Numbers and parentheses
                default:
                    model.Expression += button;
                    break;
            }

            return Json(model);
        }

        [HttpPost]
        public ActionResult ClearHistory()
        {
            if (Session["History"] != null)
            {
                var history = new List<string>();
                Session["History"] = history;
            }
            return Json(new { success = true });
        }
    }
}