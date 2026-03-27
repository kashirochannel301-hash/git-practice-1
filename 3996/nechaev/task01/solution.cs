using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();
        Console.WriteLine(CheckBrackets(input) ? "YES" : "NO");
    }
    
    static bool CheckBrackets(string str)
    {
        Stack<char> stack = new Stack<char>();
        
        foreach (char c in str)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')')
            {
                if (stack.Count == 0 || stack.Pop() != '(') return false;
            }
            else if (c == ']')
            {
                if (stack.Count == 0 || stack.Pop() != '[') return false;
            }
            else if (c == '}')
            {
                if (stack.Count == 0 || stack.Pop() != '{') return false;
            }
        }
        
        return stack.Count == 0;
    }
}