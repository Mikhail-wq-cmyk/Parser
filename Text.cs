using System;
using System.Collections.Generic;
using System.Linq;

namespace TextTokenizerLab
{
    public class Text
    {
        // Коллекция предложений
        public List<Sentence> Sentences { get; } = new();

        // Добавить предложение
        public void AddSentence(Sentence sentence)
        {
            if (sentence != null)
                Sentences.Add(sentence);
        }

        // Вывести текст целиком
        public override string ToString()
        {
            return string.Join(" ", Sentences.Select(s => s.ToString()));
        }

        // Сортировка предложений по количеству слов
        public IEnumerable<Sentence> SortByWordCount()
        {
            return Sentences.OrderBy(s => s.Words.Count());
        }

        // Сортировка предложений по длине строки
        public IEnumerable<Sentence> SortByLength()
        {
            return Sentences.OrderBy(s => s.ToString().Length);
        }

        // Поиск слов заданной длины в вопросительных предложениях
        public IEnumerable<string> FindWordsInQuestions(int length)
        {
            return Sentences
                .Where(s => s.Tokens.LastOrDefault() is Punctuation p && p.Value == "?")
                .SelectMany(s => s.Words)
                .Where(w => w.Value.Length == length)
                .Select(w => w.Value)
                .Distinct();
        }

        // Удаление слов заданной длины, начинающихся с согласной
        public void RemoveWordsByLengthAndConsonant(int length)
        {
            var consonants = "бвгджзйклмнпрстфхцчшщ";
            foreach (var sentence in Sentences)
            {
                sentence.Tokens.RemoveAll(t =>
                    t is Word w &&
                    w.Value.Length == length &&
                    consonants.Contains(char.ToLower(w.Value[0])));
            }
        }

        // Удаление стоп-слов
        public void RemoveStopWords(HashSet<string> stopWords)
        {
            foreach (var sentence in Sentences)
            {
                sentence.Tokens.RemoveAll(t =>
                    t is Word w && stopWords.Contains(w.Value.ToLower()));
            }
        }
    }
}
