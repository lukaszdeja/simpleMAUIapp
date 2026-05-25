using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Fitatu.Models
{
    public class Zjedzone
    {
        public int id { get; set; }

        public string Nazwa { get; set; }

        public double Kcal { get; set; }

        public double Bialko { get; set; }

        public double Weglowodany { get; set; }

        public double Tluszcz { get; set; }

        public int Ilosc { get; set; }

        public double ZjedzoneKalorie {
            get
            {
                return Math.Round((Kcal / 100.0) * Ilosc, 1);
            }
        }

        public double ZjedzoneBialko
        {
            get
            {
                return Math.Round((Bialko / 100.0) * Ilosc, 1);
            }
        }

        public double ZjedzoneWeglowodany
        {
            get
            {
                return Math.Round((Weglowodany / 100.0) * Ilosc, 1);
            }
        }

        public double ZjedzoneTluszcz
        {
            get
            {
                return Math.Round((Tluszcz / 100.0) * Ilosc, 1);
            }
        }
    }
}
