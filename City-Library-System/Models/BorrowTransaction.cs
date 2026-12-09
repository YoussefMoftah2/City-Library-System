using City_Library_System.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace City_Library_System.Models
{
    public class BorrowTransaction : IDisplayable
    {
        public int TransactionId { get; private set; }
        public DateOnly BorrowDate { get;private set; }
        public DateOnly DueDate { get;private set; }
        public DateOnly? ReturnDate { get;private set; }
        public Member Member { get; private set; }
        public BookCopy BookCopy { get;private set; }
        private static int _counter = 1000;
        public BorrowTransaction(Member member ,BookCopy bookCopy, int loanDays)
        {
            TransactionId=++_counter;
            Member= member;
            BookCopy= bookCopy;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate=DateOnly.FromDateTime(DateTime.Today.AddDays(loanDays));
            ReturnDate = null;
            
        }





        public string ToDisplay()
        {
            throw new NotImplementedException();
        }
    }
}
