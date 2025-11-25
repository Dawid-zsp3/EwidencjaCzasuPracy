using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwidencjaCzasuPracy
{
    public static class ZadaniaDnia
    {
        public static List<string> Lista { get; } = new List<string>(){
            "Spotkanie zespołu 10:00–11:00",
           " Analiza projektu 12:00–14:00",
           "Testy funkcjonalne 15:00–16:00"
    };
}
}