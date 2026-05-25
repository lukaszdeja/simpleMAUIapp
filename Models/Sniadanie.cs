using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Fitatu.Models
{
    [Table("Sniadanie")]
    public class Sniadanie
    {
        [PrimaryKey]
        public int id { get; set; }

        // Klucz obcy do produkty.id
        public int id_produktu { get; set; }

        // Ilość w gramach
        public int ilosc { get; set; }
    }
}
