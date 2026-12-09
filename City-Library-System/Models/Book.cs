using City_Library_System.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace City_Library_System.Models
{
    internal class Book : IDisplayable
    {

        public string ISBN { get; private set; }
        public string Title { get;private set; }
        public string AuthorName { get;private set; }
        public string Category { get;private set; }
        public int PublitionYear { get; set; }
        public Book(string iSBN, string title, string authorName, string category, int publitionYear)
        {
            ISBN = iSBN;
            Title = title;
            AuthorName = authorName;
            Category = category;
            PublitionYear = publitionYear;
        }
        public Book(string isbn,string title):this(isbn,title,"Unkown","General",0)
        {
            
        }

        public string ToDisplay()
        {
            return $"{ISBN},{Title},By{AuthorName},{PublitionYear},{Category}";
        }
    }
}
