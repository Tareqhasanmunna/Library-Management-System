using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine(string title, int itemId, int issueNumber, bool isAvailable): base(title, itemId, isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IssueNumber = issueNumber;
            IsAvailable = isAvailable;
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Issue Number: {IssueNumber}, Available: {IsAvailable}");
        }
    }
}
