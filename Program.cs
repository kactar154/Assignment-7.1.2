// 2. You are given two strings word1 and word2. Merge the strings by adding letters in alternating order,
// starting with word1. If a string is longer than the other, append the additional letters onto the end of the merged string.
//Return the merged string.



using System.Text;

string word1 = "abc";
string word2 = "pqrst";



Console.WriteLine(MergeAlternately(word1, word2));








     string MergeAlternately(string word1, string word2)
    {
        string sb = "";
    int x = 0;
    int a = word1.Length;
    int b = word2.Length;
        while (x < a || x < b)
        {
            if (x < a)
                sb += word1[x];
            if (x < b)
                sb += word2[x];
            x++;
        }
        return sb;
    }

