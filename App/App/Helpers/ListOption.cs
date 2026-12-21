namespace App.Helpers
{
    // An item in a drop-down list: the text shown and the value behind it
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
