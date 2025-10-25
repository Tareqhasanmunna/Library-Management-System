using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine()
        {
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Issue Number: {IssueNumber}, Available: {IsAvailable}");
        }
    }
}
