using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Book : LibraryItem
    {
            public string Auther { get; set; }
        public Book()
        {
        }
        public void DisplayInfo()
            {
                Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Author: {Auther}, Available: {IsAvailable}");
            }
        
    }
}
