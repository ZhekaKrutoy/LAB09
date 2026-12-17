namespace LAB09
{
    public class Widget
    {
        protected int width;
        protected int height;
        protected string caption;

        public int Width
        {
            get { return width; }
            set { width = value; }
        }

        public int Height
        {
            get { return height; }
            set { height = value; }
        }

        public string Caption
        {
            get { return caption; }
            set { caption = value; }
        }

        public Widget(int width, int height, string caption)
        {
            this.width = width;
            this.height = height;
            this.caption = caption;
        }

        public override string ToString()
        {
            return $"{GetType().Name}: Caption='{caption}', Width={width}, Height={height}";
        }
    }
}