using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
    class Book
    {
        private string title;
        private string author;
        private bool isBorrowed;

        public Book(string title , string author) 
        {
            this.title = title;
            this.author = author;
            this.isBorrowed = false;
         
        }
        
        public void SetTitle(string title)
        {
            this.title = title;
        }
        public void SetAuthor(string author)
        {  
          this.author = author;
        }
        public string GetTitle() 
        {
          return title;
        }
        public string GetAuthor() 
        {
            return author;
        }
        public bool IsBorrowed
        {
            get { return isBorrowed; }
        }
        public void Borrow()
        {
            isBorrowed = true;
        }

        public void Return()
        {
            isBorrowed = false;
        }


    }


}



