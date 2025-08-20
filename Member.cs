using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{
      abstract class Member
    {
        protected string name;
        protected int memberId;

        public Member(string name, int memberId) 
        {
            this.name = name;
            this.memberId = memberId;
        }
        public string GetName() 
        {
         return name;
        }
        public int GetMemberId() 
        {
         return memberId;
        }


        public void DisplayInfo() 
        {
             Console.WriteLine("The Member Name : "+" "+ name);
            Console.WriteLine("The Member ID : " + " " + memberId);

        }
        public abstract double LateFee(int daysLate);




    }


}
