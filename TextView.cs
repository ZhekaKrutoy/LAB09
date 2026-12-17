namespace LAB09
{
    public class TextView : Widget, IResizable
    {
        public int MaxLength { get; set; }
        public string Text { get; set; }

        public TextView(int width, int height, string caption, int maxLength, string text = "")
            : base(width, height, caption)
        {
            MaxLength = maxLength;
            Text = text;
        }

        public void Resize(int newWidth, int newHeight)
        {
            width = newWidth;
            height = newHeight;
            System.Console.WriteLine($"TextView '{caption}' resized to {width}x{height}.");
        }

        public void SetText(string newText)
        {
            if (newText.Length > MaxLength)
            {
                Text = newText.Substring(0, MaxLength);
                System.Console.WriteLine($"Text truncated to {MaxLength} characters.");
            }
            else
            {
                Text = newText;
                System.Console.WriteLine($"Text set to: '{Text}'");
            }
        }

        public override string ToString()
        {
            return base.ToString() + $", MaxLength={MaxLength}, Text='{Text}'";
        }
    }
}