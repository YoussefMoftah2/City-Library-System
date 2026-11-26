using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace City_Library_System.Models
{
    public class Librarian : LibraryUser
    {
        public Librarian(string librarinId,string name, decimal salary,string phone, DateOnly hireDate):base(name,phone)
        {
            LibrarinId = librarinId;
            Salary = salary;
            HireDate = hireDate;
        }

        public string LibrarinId { get; private set; } = null!;
        public decimal Salary { get; private set; }
        public DateOnly HireDate { get; private set; }

        public override string ToDisplay()
        {
            return $@"ID:{LibrarinId}
            Name:{Name}
            Phone:{Phone}
            Salary{Salary}
            Hired:{HireDate}";
        }
    }
}
