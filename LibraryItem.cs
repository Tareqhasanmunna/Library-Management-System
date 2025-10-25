using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem()
        {
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Available: {IsAvailable}");
        }
    }
}
