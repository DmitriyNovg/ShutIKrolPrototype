namespace ShutIKrolPrototype.Models
{
    using System;
    using System.Collections.Generic;

    public partial class BookGenres
    {
        public int BookId { get; set; }
        public int GenreId { get; set; }

        public virtual Books Books { get; set; }
        public virtual Genres Genres { get; set; }
    }
}