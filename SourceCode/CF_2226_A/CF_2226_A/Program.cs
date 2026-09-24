/*Bismillahir Rahmanir Rahim
Mohammed Yonose
100 CF Problems For Coding Skill Development
Codeforces_2266_A
*/

using System;

class Programme
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());

        for (int i = 0; i < t; i++)
        {
            int n = int.Parse(Console.ReadLine());

            string[] input = Console.ReadLine().Split();

            int a1 = int.Parse(input[0]);
            int a2 = int.Parse(input[1]);
            int a3 = int.Parse(input[2]);

            int strong = Math.Min(a1, Math.Min(a2, a3));

            Console.WriteLine(n - strong);
        }        
    }
}