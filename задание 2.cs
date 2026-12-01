using System;
using System.Text;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine() ?? "";
        string t = Console.ReadLine() ?? "";

        int[] result = FindAllOccurrences(s, t);

        var sb = new StringBuilder();
        for (int i = 0; i < result.Length; i++)
        {
            if (i > 0) sb.Append(' ');
            sb.Append(result[i]);
        }
        Console.WriteLine(sb.ToString());
    }

    // Префикс-функция: pi[i] — длина наибольшего собственного префикса,
    // совпадающего с суффиксом подстроки str[0..i]
    static int[] PrefixFunction(string str)
    {
        int n = str.Length;
        int[] pi = new int[n];
        for (int i = 1; i < n; i++)
        {
            int j = pi[i - 1];
            while (j > 0 && str[i] != str[j])
                j = pi[j - 1];
            if (str[i] == str[j])
                j++;
            pi[i] = j;
        }
        return pi;
    }

    static int[] FindAllOccurrences(string s, string t)
    {
        // T длиннее S — вхождений нет
        if (t.Length > s.Length) return Array.Empty<int>();

        string combined = t + "#" + s;
        int[] pi = PrefixFunction(combined);

        // Сначала посчитаем вхождения, чтобы один раз выделить массив
        int count = 0;
        for (int i = t.Length + 1; i < combined.Length; i++)
            if (pi[i] == t.Length) count++;

        int[] indices = new int[count];
        int k = 0;
        for (int i = t.Length + 1; i < combined.Length; i++)
            if (pi[i] == t.Length)
                indices[k++] = i - 2 * t.Length; // позиция вхождения в S

        return indices;
    }
}
