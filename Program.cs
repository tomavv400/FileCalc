using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileCalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "input.txt";
            string output = "output.txt";

            string[] lines = FileIO.ReadFromFile(input).Split('\n');

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();
                if (trimmedLine == "")
                    continue;

                string expression = trimmedLine.Replace(" = ?", "");
                string[] parts = expression.Split(' ');

                double num1 = double.Parse(parts[0]);
                string op = parts[1];
                double num2 = double.Parse(parts[2]);

                string result = "";

                if (op == "+")
                {
                    result = (num1 + num2).ToString();
                }
                else if (op == "-")
                {
                    result = (num1 - num2).ToString();
                }
                else if (op == "*")
                {
                    result = (num1 * num2).ToString();
                }
                else if (op == "/")
                {
                    if (num2 == 0)
                    {
                        result = "Ошибка: на ноль делить нельзя!";
                    }
                    else
                    {
                        result = (num1 / num2).ToString();
                    }
                }

                string outputLine = $"{num1} {op} {num2} = {result}";
                FileIO.WriteToFile(output, outputLine);
            }
        }
    }
}