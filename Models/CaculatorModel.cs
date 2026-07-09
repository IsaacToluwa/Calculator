using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Calculator.Models
{
        public class CalculatorModel
        {
            public string Expression { get; set; }
            public string Result { get; set; }
            public double MemoryValue { get; set; }
            public bool HasMemory { get; set; }
            public List<string> History { get; set; }

            public CalculatorModel()
            {
                History = new List<string>();
                MemoryValue = 0;
                HasMemory = false;
                Expression = "";
                Result = "";
            }
        }

        public class CalculationHistory
        {
            public int Id { get; set; }
            public string Expression { get; set; }
            public string Result { get; set; }
            public DateTime Timestamp { get; set; }
        }
    }