namespace TextTokenizerLab
{
    public class Word : IToken
    {
        public string Value { get; }
        public Punctuation? TrailingPunctuation { get; }

        public Word(string value, Punctuation? punctuation = null)
        {
            Value = value;
            TrailingPunctuation = punctuation;
        }

        public override string ToString()
        {
            return TrailingPunctuation == null ? Value : Value + TrailingPunctuation.Value;
        }
    }
}
