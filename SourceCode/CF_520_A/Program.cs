/*Bismillahir Rahmanir Rahim
Mohammed Yonose
100 CF Problems For Coding Skill Development
Codeforces_520_A
*/

using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());

        string s = Console.ReadLine().ToLower();

        bool[] alphabet = new bool[26];

        foreach (char c in s)
        {
            alphabet[c - 'a'] = true;
        }

        foreach (bool found in alphabet)
        {
            if (!found)
            {
                Console.WriteLine("NO");
                return;
            }
        }

        Console.WriteLine("YES");
    }
}
