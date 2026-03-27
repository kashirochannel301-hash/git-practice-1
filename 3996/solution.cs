using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Чтение строки
        string input = Console.ReadLine();
        
        // Проверка скобок
        string result = CheckBrackets(input) ? "YES" : "NO";
        Console.WriteLine(result);
    }
    
    static bool CheckBrackets(string str)
    {
        Stack<char> stack = new Stack<char>();
        Dictionary<char, char> brackets = new Dictionary<char, char>
        {
            {')', '('},
            {']', '['},
            {'}', '{'}
        };
        
        foreach (char c in str)
        {
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}')
            {
                if (stack.Count == 0 || stack.Pop() != brackets[c])
                {
                    return false;
                }
            }
        }
        
        return stack.Count == 0;
    }
}