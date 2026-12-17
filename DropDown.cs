using System.Collections.Generic;

namespace LAB09
{
    public class DropDown : Widget, IClickable
    {
        public List<string> Items { get; set; }
        public string SelectedItem { get; set; }

        public DropDown(int width, int height, string caption, List<string> items)
            : base(width, height, caption)
        {
            Items = items ?? new List<string>();
            SelectedItem = Items.Count > 0 ? Items[0] : null;
        }

        public void Click()
        {
            System.Console.WriteLine($"DropDown '{caption}' opened.");
        }

        public void AddItem(string item)
        {
            Items.Add(item);
            System.Console.WriteLine($"Item '{item}' added to DropDown '{caption}'.");
        }

        public void SelectItem(string item)
        {
            if (Items.Contains(item))
            {
                SelectedItem = item;
                System.Console.WriteLine($"Selected item in '{caption}': {SelectedItem}");
            }
            else
            {
                System.Console.WriteLine($"Item '{item}' not found in DropDown '{caption}'.");
            }
        }

        public override string ToString()
        {
            return base.ToString() + $", ItemsCount={Items.Count}, SelectedItem='{SelectedItem}'";
        }
    }
}