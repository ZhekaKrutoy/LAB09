using System;
using System.Collections.Generic;
using LAB09;

namespace LAB09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grid window = new Grid(2, 2, 800, 600, "Main Window");

            Button btn = new Button(100, 40, "Button1", "Click Me");
            TextView tv = new TextView(200, 30, "TextView1", 20, "Initial text");
            DropDown dd = new DropDown(150, 30, "DropDown1", new List<string> { "Option 1", "Option 2" });
            Button btn2 = new Button(100, 40, "Button2", "Save");

            window.AddToGrid(btn, 0, 0);
            window.AddToGrid(tv, 0, 1);
            window.AddToGrid(dd, 1, 0);
            window.AddToGrid(btn2, 1, 1);

            window.ShowAllElements();

            Console.WriteLine("\n--- Check occupied cell ---");
            window.AddToGrid(new Button(100, 40, "Button3", "Extra"), 0, 0);

            Console.WriteLine("\n--- Click and Resize ---");
            btn.Click();
            tv.Resize(300, 50);
            dd.Click();
            tv.SetText("This text is definitely longer than twenty characters");
            dd.AddItem("Option 3");
            dd.SelectItem("Option 3");

            Console.WriteLine("\n--- Check NeedResize ---");
            Console.WriteLine($"Need resize for 3x3: {window.NeedResize(3, 3)}");
            Console.WriteLine($"Need resize for 2x2: {window.NeedResize(2, 2)}");

            window.Resize(1024, 768);

            Console.WriteLine("\n--- Remove element ---");
            window.DeleteFromGrid(tv);
            window.ShowAllElements();

            Console.ReadLine();
        }
    }
}