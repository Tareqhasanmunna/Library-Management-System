using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; } = true;

        public LibraryItem(string title, int itemId, bool isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Available: {IsAvailable}");
        }
    }
}
