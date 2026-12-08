using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace City_Library_System.Models
{
    public class Member : LibraryUser
    {
        public string MembershipId { get; private set; } = null!;
        public DateOnly? DateOfBirth { get;private  set; }
        public string? Email { get; private  set; }
        public DateOnly MemebershipDate { get;private set; }
        private readonly List<BorrowTransaction> _transactions=new List<BorrowTransaction>();
        public IReadOnlyList<BorrowTransaction> Transactions => _transactions;
        
        private static int _counter = 1;

        public Member(string name, DateOnly? dateOfBirth, string? email,string phone, DateOnly memebershipDate):base(name,phone)
        {
            MembershipId =$"MEM-{_counter++:D3}";
            DateOfBirth = dateOfBirth;
            Email = email;
            MemebershipDate = memebershipDate;
        }
        public Member(string name,string phone ):this(name,null,null,phone, DateOnly.FromDateTime(DateTime.Now))
        {
        }
       

        public void AddTransaction(BorrowTransaction transaction)
        {
            _transactions.Add(transaction);
          
        }
        public string GetHisitoryDisplay()
        {
            if (Transactions.Count == 0)
                return "No Transaction Found";

            StringBuilder result = new StringBuilder();//String Builder Is Mutibale If There Modification  StringBuilder Better Than String For Memory
            for (int i = 0; i < Transactions.Count; i++)
            {
                result.AppendLine(Transactions[i].ToDisplay());//Delegation:Class BorrowTransaction Responsible For Display The Data Using It's Display Method
            }
            return result.ToString();
        }

        public override string ToDisplay()
        {
            return $@"Id:{MembershipId}
Name:{Name}
Phone:{Phone}
Email:{Email ?? "N/A"}
Joined:{MemebershipDate}
Borrowes:{Transactions.Count}";
        }
    }
}
