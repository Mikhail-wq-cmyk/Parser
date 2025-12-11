using System;
using System.IO;
using System.Xml.Serialization;
using System.Linq;
using System.Collections.Generic;

namespace TextTokenizerLab
{
    // Класс для сериализации текста
    [XmlRoot("text")]
    public class SerializableText
    {
        [XmlElement("sentence")]
        public List<SerializableSentence> Sentences { get; set; } = new();
    }

    public class SerializableSentence
    {
        [XmlElement("word")]
        public List<string> Words { get; set; } = new();
    }

    public class XmlExporter
    {
        public void Export(Text text, string path)
        {
            // Преобразуем наш объект Text в сериализуемую структуру
            var serializable = new SerializableText
            {
                Sentences = text.Sentences.Select(s => new SerializableSentence
                {
                    Words = s.Words.Select(w => w.Value).ToList()
                }).ToList()
            };

            // Сериализация в XML
            var serializer = new XmlSerializer(typeof(SerializableText));
            using var writer = new StreamWriter(path);
            serializer.Serialize(writer, serializable);
        }
    }
}
