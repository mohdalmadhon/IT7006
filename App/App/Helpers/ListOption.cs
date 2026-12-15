namespace App.Helpers
{
    public class ListOption
    {
        public ListOption(string text, object value)
        {
            Text = text ?? string.Empty;
            Value = value;
        }

        public string Text { get; }

        public object Value { get; }

        public override string ToString()
        {
            return Text;
        }
    }
}
