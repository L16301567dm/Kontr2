using System.Runtime.Intrinsics.X86;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "В начале было \"Слово\". Но не каждое слово – это слово. Кое-какие слова выглядят иначе! It's an example for those words? Во-первых – подходит, " +
                "а 2-е слово нет. Ну и цифры: 1, 1.5 и -25 (тоже не слова).";
            var topletter = GetMostCommonLetter(text);
            Console.WriteLine(topletter);

            var letters = GetLetters(text);
            Console.WriteLine(string.Join(",", letters));

            var words = GetWords(text);
            Console.WriteLine(string.Join("|", words));

            //var sentenses = GetSentenses(text);
            //Console.WriteLine();

        }
        static (char, int) GetMostCommonLetter (string text)
        {
            int maxcnt = int.MinValue;
            char mostchar = '\0';
            for(int i = 0; i < text.Length; i++)
            {
                int cnt = 0;
                if (text[i] == ' ') continue;
                for(int j = 0; j < text.Length; j++)
                {
                    if (text[i] == text[j]) cnt++;
                }
                if(cnt > maxcnt)
                {
                    maxcnt = cnt;
                    mostchar = text[i];
                }
            }
            (char, int) answer = (mostchar, maxcnt);
            return answer;
        }
        static List<char> GetLetters(string text)
        {
            var letters = new List<char>();
            for(int i = 0; i < text.Length; i++)
            {
                if (Char.IsLetter(text[i]))
                {
                    int cnt = 0;
                    for (int j = 0; j < letters.Count; j++)
                    {
                        if (letters[j] == text[i]) cnt++;
                    }
                    if (cnt == 0) letters.Add(text[i]);
                }
            }
            return letters;
        }

        static string[] GetWords(string text)
        {
            int cnt = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (Char.IsLetter(text[i])) 
                {
                    
                    cnt++;
                    for(int j = i; j < text.Length; j++)
                    {
                        if (!Char.IsLetter(text[j]) && !Char.IsLetter(text[j + 1]) || text[j] == ' ')
                        {
                            i = j;
                            break;
                        }
                    }
                }
            }
            string[] words = new string[cnt];
            int index = 0;
            for (int i = 0; i < text.Length; i++)
            {
                if (Char.IsLetter(text[i]))
                {
                    for (int j = i; j < text.Length; j++)
                    {
                        if (!Char.IsLetter(text[j]) && !Char.IsLetter(text[j + 1]) || text[j] == ' ')
                        {
                            words[index++] = text[i..j];
                            i = j;
                            break;
                        }
                    }
                }
            }
            return words;
            
        }
        //static void GetSentenses(string text)
        //{

        //}
    }
}
