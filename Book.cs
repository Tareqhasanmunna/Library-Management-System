using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class Book : LibraryItem
    {
            public string Auther { get; set; }
        public Book(string title, int itemId, string auther, bool isAvailable): base(title, itemId, isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }
        public void DisplayInfo()
            {
                Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Author: {Auther}, Available: {IsAvailable}");
            }
        
    }
}
