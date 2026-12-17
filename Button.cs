namespace LAB09
{
    public class Button : Widget, IClickable
    {
        public string Text { get; set; }
        public bool IsEnabled { get; set; }

        public Button(int width, int height, string caption, string text, bool isEnabled = true)
            : base(width, height, caption)
        {
            Text = text;
            IsEnabled = isEnabled;
        }

        public void Click()
        {
            if (IsEnabled)
            {
                System.Console.WriteLine($"Button '{Text}' clicked.");
            }
            else
            {
                System.Console.WriteLine($"Button '{Text}' is disabled.");
            }
        }

        public override string ToString()
        {
            return base.ToString() + $", Text='{Text}', IsEnabled={IsEnabled}";
        }
    }
}