namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book b1 = new Book("The Great Gatsby", 1, "F. Scott Fitzgerald", true);
            Book b2 = new Book("1984", 2, "George Orwell", true);
            Magazine m1 = new Magazine("National Geographic", 3, 202, true);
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
