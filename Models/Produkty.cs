using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Fitatu.Models
{
    [Table("produkty")]
    public class Produkt
    {
        [PrimaryKey, AutoIncrement]
        public int id { get; set; }

        public string Nazwa { get; set; }

        public double Kcal { get; set; }

        public double Bialko { get; set; }

        public double Weglowodany { get; set; }

        public double Tluszcz { get; set; }
    }
}
