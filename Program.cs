using System;
using System.IO;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Оберіть дію: 1 - Закодувати, 2 - Декодувати");
string choice = Console.ReadLine();
Console.WriteLine("Уведіть назву файла:");
string fileName = Console.ReadLine();
if (!File.Exists(fileName))
{
    Console.WriteLine("Файл не знайдено!");
    return;
}
if (choice == "1")
{
    string outputFileName = fileName + ".base64";
    byte[] fileBytes = File.ReadAllBytes(fileName);
    string encodedString = Coder(fileBytes);
    using (StreamWriter sw = new StreamWriter(outputFileName, false, Encoding.ASCII))
    {
        for (int i = 0; i < encodedString.Length; i += 76)
        {
            int length = Math.Min(76, encodedString.Length - i);
            sw.WriteLine(encodedString.Substring(i, length));
        }
    }
    Console.WriteLine($"Файл успішно закодовано: {outputFileName}");
}
else if (choice == "2")
{
    string outputFileName = fileName.EndsWith(".base64") ? fileName.Replace(".base64", "") : "decoded_" + fileName;
    string[] lines = File.ReadAllLines(fileName);
    StringBuilder sb = new StringBuilder();

    for (int i = 0; i < lines.Length; i++)
    {
        string line = lines[i].Replace("\r", "").Replace("\n", "");
        if (line.StartsWith("-")) continue;
        if (i < lines.Length - 1 && line.Length != 76 && line.Length != 0)
        {
            Console.WriteLine($"Рядок {i + 1}: Некоректна довжина рядку ({line.Length})");
            return;
        }
        if (line.Contains("-"))
        {
            Console.WriteLine($"Рядок {i + 1}, символ {line.IndexOf('-') + 1}: Некоректний вхідний символ ('-')");
            return;
        }
        sb.Append(line);
    }
    try
    {
        byte[] decodedBytes = Decoder(sb.ToString(), out string msg);
        if (msg != null)
        {
            Console.WriteLine(msg);
            return;
        }
        File.WriteAllBytes(outputFileName, decodedBytes);
        Console.WriteLine($"Файл успішно декодовано: {outputFileName}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }
}

string Coder(byte[] bytes)
{
    string A = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+\\";
    StringBuilder result = new StringBuilder();
    for (int i = 0; i < bytes.Length; i += 3)
    {
        byte x0 = bytes[i];
        byte x1 = (i + 1 < bytes.Length) ? bytes[i + 1] : (byte)0;
        byte x2 = (i + 2 < bytes.Length) ? bytes[i + 2] : (byte)0;
        result.Append(A[x0 >> 2]);
        result.Append(A[((x0 & 3) << 4) | (x1 >> 4)]);
        result.Append((i + 1 < bytes.Length) ? A[((x1 & 15) << 2) | (x2 >> 6)] : '=');
        result.Append((i + 2 < bytes.Length) ? A[x2 & 63] : '=');
    }
    return result.ToString();
}

byte[] Decoder(string str, out string msg)
{
    msg = null;
    string A = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+\\";
    for (int i = 0; i < str.Length; i++)
    {
        if (str[i] != '=' && A.IndexOf(str[i]) == -1)
        {
            msg = $"Некоректний вхідний символ ('{str[i]}')";
            return null;
        }
    }
    int firstP = str.IndexOf('=');
    if (firstP != -1 && firstP < str.Length - 2)
    {
        msg = "Неправильне використання паддінгу";
        return null;
    }
    int padding = str.EndsWith("==") ? 2 : (str.EndsWith("=") ? 1 : 0);
    byte[] bytes = new byte[(str.Length * 3 / 4) - padding];
    int I = 0;
    for (int i = 0; i < str.Length; i += 4)
    {
        int y0 = A.IndexOf(str[i]);
        int y1 = A.IndexOf(str[i + 1]);
        int y2 = (str[i + 2] == '=') ? 0 : A.IndexOf(str[i + 2]);
        int y3 = (str[i + 3] == '=') ? 0 : A.IndexOf(str[i + 3]);
        bytes[I++] = (byte)((y0 << 2) | (y1 >> 4));
        if (I < bytes.Length) bytes[I++] = (byte)((y1 << 4) | (y2 >> 2));
        if (I < bytes.Length) bytes[I++] = (byte)((y2 << 6) | y3);
    }
    return bytes;
}