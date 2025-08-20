using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    class Teacher : Member , IBorrowable
    {
        public Teacher(string name, int memberId) : base(name, memberId)
        {
        }

        public void BorrowBook(Book book)
        {
            if (!book.IsBorrowed)
            {
                book.Borrow();
                Console.WriteLine("The Teacher : " + name + "  Borrowed the Book : " + book.GetTitle());
            }
            else
            {
                Console.WriteLine("The Book : " + book.GetTitle() + "   is already borrowed.");
            }
        }

        public void ReturnBook(Book book)
        {
            if (book.IsBorrowed)
            {
                book.Return();
                Console.WriteLine("The Teacher : " + name + "  Returned the Book : " + book.GetTitle());
            }
            else
            {
                Console.WriteLine("The Book : " + book.GetTitle() + " was not borrowed.");
            }
        }
        public override double LateFee(int daysLate)
        {
            return daysLate * 0.2;
        }

    }
}
