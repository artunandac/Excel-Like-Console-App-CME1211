using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Console_Excel_12_12_25
{
    internal class Program
    {
        //string.Contains(variable);
        static string AssignValue(string input)
        {
            string cell_pos, data_type, value;
            int startpoint = input.IndexOf("(");
            int endpoint = input.IndexOf(")");
            input = input.Substring(startpoint + 1, endpoint-startpoint - 1);
            input.Trim();
            string [] splittedinput = input.Split(',');
            cell_pos = splittedinput[0];
            data_type = splittedinput[1];
            value = splittedinput[2];

            return cell_pos+data_type+value;
        }

        static void Main(string[] args)
        {
            string test = Console.ReadLine();
            Console.WriteLine(AssignValue(test));
        }
    }
}
