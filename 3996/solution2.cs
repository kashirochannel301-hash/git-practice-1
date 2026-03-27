using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Чтение из файла input.txt
        string fileName = args.Length > 0 ? args[0] : "input.txt";
        
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не найден!");
            return;
        }
        
        string text = File.ReadAllText(fileName);
        
        // Разделяем на слова (удаляем пустые элементы)
        string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r', '.' , ',', '!', '?' }, 
                                     StringSplitOptions.RemoveEmptyEntries);
        
        // Переворачиваем порядок слов
        Array.Reverse(words);
        
        // Соединяем с одним пробелом
        string result = string.Join(" ", words);
        
        // Выводим результат
        Console.WriteLine(result);
        
        // Сохраняем в файл output.txt
        File.WriteAllText("output.txt", result);
    }
}