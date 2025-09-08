using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScraperFinal
{
    public class Site
    {
        public string Nume { get; set; }
        public string URL { get; set; }
        public string CSSSelectorNume { get; set; }
        public string CSSSelectorPret { get; set; }
        public string Search { get; set; }
        //public string SearchByType { get; set; } // Noua proprietate

        public Site(string nume, string url, string cssSelectorNume, string cssSelectorPret, string search)
        {
            Nume = nume;
            URL = url;
            CSSSelectorNume = cssSelectorNume;
            CSSSelectorPret = cssSelectorPret;
            Search = search;
           // SearchByType = searchByType;
        }
    }
}
