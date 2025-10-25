namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book b1 = new Book
            {
                ItemId = 1,
                Title = "To Kill a Mockingbird",
                Auther = "Harper Lee",
                IsAvailable = true,
            };
        
            Book b2 = new Book
            {
                ItemId = 2,
                Title = "1984",
                Auther = "George Orwell",
                IsAvailable = true,
            };
            Magazine m1 = new Magazine
            {
                ItemId = 3,
                Title = "National Geographic",
                IssueNumber = 202,
                IsAvailable = true,
            };

            b1.DisplayInfo();
            b2.DisplayInfo();
            m1.DisplayInfo();

            b1.IsAvailable = false;
            Console.WriteLine($"After borrowing '{b1.Title}':");

            b1.DisplayInfo();
            b2.DisplayInfo();
            m1.DisplayInfo();


        }
    }
}
