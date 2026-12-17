using System;

namespace LAB09
{
    public class Grid : Widget, IResizable
    {
        public int Rows { get; set; }
        public int Columns { get; set; }
        public Widget[,] Elements { get; set; }

        public Grid(int rows, int columns, int width, int height, string caption)
            : base(width, height, caption)
        {
            Rows = rows;
            Columns = columns;
            Elements = new Widget[rows, columns];
        }

        public void AddToGrid(Widget w, int row, int column)
        {
            if (w == null)
            {
                Console.WriteLine("Cannot add null widget.");
                return;
            }

            if (row < 0 || row >= Rows || column < 0 || column >= Columns)
            {
                Console.WriteLine($"Position ({row}, {column}) is out of grid bounds.");
                return;
            }

            if (Elements[row, column] != null)
            {
                Console.WriteLine($"Cell ({row}, {column}) is already occupied.");
                return;
            }

            Elements[row, column] = w;
            Console.WriteLine($"Widget '{w.Caption}' added to cell ({row}, {column}).");
        }

        public void DeleteFromGrid(Widget w)
        {
            if (w == null)
            {
                return;
            }

            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (Elements[i, j] == w)
                    {
                        Elements[i, j] = null;
                        Console.WriteLine($"Widget '{w.Caption}' removed from cell ({i}, {j}).");
                        return;
                    }
                }
            }

            Console.WriteLine($"Widget '{w.Caption}' not found in grid.");
        }

        public void ShowAllElements()
        {
            Console.WriteLine($"Grid '{caption}' elements ({Rows}x{Columns}):");
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    if (Elements[i, j] != null)
                    {
                        Console.WriteLine($"[{i},{j}] {Elements[i, j]}");
                    }
                    else
                    {
                        Console.WriteLine($"[{i},{j}] (empty)");
                    }
                }
            }
        }

        public bool NeedResize(int newRows, int newCols)
        {
            return newRows > Rows || newCols > Columns;
        }

        public void Resize(int newWidth, int newHeight)
        {
            width = newWidth;
            height = newHeight;
            Console.WriteLine($"Grid '{caption}' resized to {width}x{height}.");
        }

        public override string ToString()
        {
            return base.ToString() + $", Rows={Rows}, Columns={Columns}";
        }
    }
}