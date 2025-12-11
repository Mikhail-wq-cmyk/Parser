using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace TextTokenizerLab
{
    class Program
    {
        static void Main(string[] args)
        {
            // Пример исходного текста
            string inputText = "Mary had a little lamb. Aesop and friends? Это пример текста для токенизации.";

            // Создаем парсер
            var parser = new TextParser();
            Text text = parser.Parse(inputText);

            Console.WriteLine("=== Исходный текст ===");
            foreach (var sentence in text.Sentences)
                Console.WriteLine(sentence.ToString());

            // 1. Сортировка по количеству слов
            Console.WriteLine("\n=== Сортировка по количеству слов ===");
            foreach (var sentence in text.Sentences.OrderBy(s => s.Words.Count()))
                Console.WriteLine(sentence.ToString());

            // 2. Сортировка по длине предложения
            Console.WriteLine("\n=== Сортировка по длине предложения ===");
            foreach (var sentence in text.Sentences.OrderBy(s => s.ToString().Length))
                Console.WriteLine(sentence.ToString());

            // 3. Поиск слов заданной длины в вопросительных предложениях
            Console.WriteLine("\n=== Слова длиной 5 в вопросительных предложениях ===");
            var words = text.Sentences
                .Where(s => s.Tokens.LastOrDefault() is Punctuation p && p.Value == "?")
                .SelectMany(s => s.Words)
                .Where(w => w.Value.Length == 5)
                .Select(w => w.Value)
                .Distinct();

            foreach (var word in words)
                Console.WriteLine(word);

            // 4. Удаление слов длиной 3, начинающихся с согласной
            Console.WriteLine("\n=== Удаление слов длиной 3, начинающихся с согласной ===");
            RemoveWordsByLengthAndConsonant(text, 3);
            foreach (var sentence in text.Sentences)
                Console.WriteLine(sentence.ToString());

            // 5. Замена слов длиной 4 на "****" в первом предложении
            Console.WriteLine("\n=== Замена слов длиной 4 на **** в первом предложении ===");
            ReplaceWordsInSentence(text.Sentences[0], 4, "****");
            Console.WriteLine(text.Sentences[0].ToString());

            // 6. Удаление стоп-слов
            Console.WriteLine("\n=== Удаление стоп-слов ===");
            var stopWords = new HashSet<string>(new[] { "и", "на", "не", "он", "она", "они", "это" });
            RemoveStopWords(text, stopWords);
            foreach (var sentence in text.Sentences)
                Console.WriteLine(sentence.ToString());

            // 7. Экспорт в XML
            Console.WriteLine("\n=== Экспорт в XML ===");
            var exporter = new XmlExporter();
            exporter.Export(text, "output.xml");
            Console.WriteLine("Текст экспортирован в output.xml");
        }

        // Методы для обработки текста (можно вынести в отдельный класс)
        static void RemoveWordsByLengthAndConsonant(Text text, int length)
        {
            var consonants = "бвгджзйклмнпрстфхцчшщ";
            foreach (var sentence in text.Sentences)
            {
                sentence.Tokens.RemoveAll(t =>
                    t is Word w &&
                    w.Value.Length == length &&
                    consonants.Contains(char.ToLower(w.Value[0])));
            }
        }

        static void ReplaceWordsInSentence(Sentence sentence, int length, string replacement)
        {
            for (int i = 0; i < sentence.Tokens.Count; i++)
            {
                if (sentence.Tokens[i] is Word w && w.Value.Length == length)
                    sentence.Tokens[i] = new Word(replacement, w.TrailingPunctuation);
            }
        }

        static void RemoveStopWords(Text text, HashSet<string> stopWords)
        {
            foreach (var sentence in text.Sentences)
            {
                sentence.Tokens.RemoveAll(t =>
                    t is Word w && stopWords.Contains(w.Value.ToLower()));
            }
        }
    }
}
