using System;
using System.Text.RegularExpressions;

namespace TextTokenizerLab
{
    public class TextParser
    {
        // Регулярное выражение для поиска предложений
        private static readonly Regex SentenceRegex = new(@"[^.!?]+[.!?]", RegexOptions.Multiline);

        // Регулярное выражение для поиска слов и знаков препинания
        private static readonly Regex TokenRegex = new(@"[\w]+|[.,!?;:]", RegexOptions.Multiline);

        public Text Parse(string input)
        {
            var text = new Text();

            // Находим все предложения
            foreach (Match sentenceMatch in SentenceRegex.Matches(input))
            {
                var sentence = new Sentence();

                // Находим все токены внутри предложения
                foreach (Match tokenMatch in TokenRegex.Matches(sentenceMatch.Value))
                {
                    string token = tokenMatch.Value;

                    if (IsPunctuation(token))
                        sentence.AddToken(new Punctuation(token));
                    else
                        sentence.AddToken(new Word(token));
                }

                text.AddSentence(sentence);
            }

            return text;
        }

        // Проверка: является ли токен знаком препинания
        private bool IsPunctuation(string token)
        {
            return Regex.IsMatch(token, @"[.,!?;:]");
        }
    }
}
