using System;
using System.Collections.Generic;
using System.Linq;

namespace TextTokenizerLab
{
    public class Sentence
    {
        // Коллекция токенов (слова и знаки препинания)
        public List<IToken> Tokens { get; } = new();

        // Удобное свойство для получения только слов
        public IEnumerable<Word> Words => Tokens.OfType<Word>();

        // Добавить токен
        public void AddToken(IToken token)
        {
            if (token != null)
                Tokens.Add(token);
        }

        // Представление предложения в виде строки
        public override string ToString()
        {
            // Склеиваем токены с пробелами, но знаки препинания без пробела перед ними
            var result = "";
            foreach (var token in Tokens)
            {
                if (token is Punctuation)
                    result += token.Value; // без пробела
                else
                {
                    if (result.Length > 0)
                        result += " ";
                    result += token.Value;
                }
            }
            return result;
        }
    }
}
