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
        private const decimal _finePerDay = 10m;
        private static int _counter = 1000;
        private const string _dateFormat = "dd/MM/yyyy";

        public int TransactionId { get; private set; }
        public DateOnly BorrowDate { get;private set; }
        public DateOnly DueDate { get;private set; }
        public DateOnly? ReturnDate { get;private set; }
        public Member Member { get; private set; }
        public BookCopy BookCopy { get;private set; }
        public BorrowTransaction(Member member ,BookCopy bookCopy, int loanDays)
        {
            TransactionId=++_counter;
            Member= member;
            BookCopy= bookCopy;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate=DateOnly.FromDateTime(DateTime.Today.AddDays(loanDays));
            ReturnDate = null;
            
        }
        public bool IsReturned() => ReturnDate.HasValue;//If Return Date Has Value So The Book Is Returned
        public decimal CalculateFine()
        {
            DateOnly effDate = ReturnDate ?? DateOnly.FromDateTime(DateTime.Now);

            int overDueDays = effDate.DayNumber - DueDate.DayNumber;
            if (overDueDays > 0)
            {
                return overDueDays*_finePerDay;
            }
            else
                return 0;

        }
        public decimal CalculateFine(DateOnly returnDate)
        {
            int overDueDays = returnDate.DayNumber - DueDate.DayNumber;
            if (overDueDays > 0)
            {
                return overDueDays * _finePerDay;
            }
            else
                return 0;


        }
        public void MarkReturned(DateOnly returnDate)
        {
            ReturnDate = returnDate;

        }





        public string ToDisplay()
        {
            string Status = ReturnDate.HasValue ? "Returned" : "Active";
            decimal fine=CalculateFine();
            string fineLine = fine > 0 ? $"{fine:f2}EGP" : "None";
            string retrunInfo = ReturnDate.HasValue ? ReturnDate.Value.ToString(_dateFormat): "Not Returned Yet";
            return $@"----Transaction#-----{TransactionId}
Book:{BookCopy.Book.Title}
CopyId:{BookCopy.CopyID}
Borrowed:{BorrowDate.ToString(_dateFormat)}
Due:{DueDate.ToString(_dateFormat)}
Returned:{retrunInfo}
Status:{Status}
Fine:{fineLine}"
        }
    }
}
