using City_Library_System.Contracts;
using City_Library_System.Models.Enum;

namespace City_Library_System.Models
{
    public class BookCopy : IDisplayable, IBorrowable
    {
        public string CopyId { get; private set; }
        public string Condition { get; private set; }
        public CopyStatus Status { get;private set; }
        public Book Book { get;private set; }//each bookcopy related to specific book 
        public BorrowTransaction? ActiveTransaction { get;private set; }
        public BookCopy(string copyid,Book book,string Condition="Good")
                {
            copyid = CopyId;
            book = Book;
            Condition = Condition;
            Status = CopyStatus.Avilable;

                    
                }

        public string ToDisplay()
        {
            return $"Copy [{CopyId}]-[{Book.Title}]-[{Condition}]-[{Status}]";
        }

        public void Borrow(Member member, int loanDays = 14)
        {
            //Cehck Book Copy
            if (!IsAvailable())
                throw new InvalidOperationException($"Copy {CopyId}Is Not Avilable [{Status}]");

            //Change Status Book Copy
            Status = CopyStatus.Borowwed;
            //Create Transaction
            ActiveTransaction = new BorrowTransaction(member, this, loanDays);
            //Add Tran To member
            member.AddTransaction(ActiveTransaction);//Add Transaction History To The Member 
        }

        public decimal Return()
        {
            if (ActiveTransaction == null)
                throw new InvalidOperationException("No Active Transactions For This Copy");
            if (Status != CopyStatus.Borowwed)
                throw new InvalidOperationException($"Copy {CopyId}Is Not Borowwed");
            ActiveTransaction.MarkReturned(DateOnly.FromDateTime(DateTime.Today));
            decimal fine = ActiveTransaction.CalculateFine();
            Status = CopyStatus.Avilable;
            ActiveTransaction = null;
            return fine;

        }

        public bool IsAvailable()
        {
       return Status==CopyStatus.Avilable;
        }
    }
}