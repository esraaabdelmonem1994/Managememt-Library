using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Management_Library.Domain.Entities
{
    public class Book
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public string Category { get; set; }

        public int PublicationYear { get; set; }
        public bool IsAvailable { get; set; } = true;


        public Book(string title, string author, string isbn, string category, int publicationYear)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            Category = category;
            PublicationYear = publicationYear;
        }
    }
}
