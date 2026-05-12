using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace doga_Telegi_Sandor_Levente_2026._02._12
{
    public class Auto
    {
        /*márka (pl. "Toyota")
        típus (pl. "Corolla")
        gyártási év
        üzemanyag fogyasztás (liter/100 km)
        megtett kilométerek száma
        */
        public Auto(string marka, string tipus, int gyartasiEv, int uzemanyagFogyasztas, int megtettKm)
        {
            Marka = marka;
            Tipus = tipus;
            GyartasiEv = gyartasiEv;
            UzemanyagFogyasztas = uzemanyagFogyasztas;
            MegtettKm = megtettKm;
        }

        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int GyartasiEv { get; set; }
        public int UzemanyagFogyasztas { get; set; }
        public int MegtettKm { get; set; }

        public int eletkor()
        {
            int gyartasiEv = DateTime.Now.Year;
            return gyartasiEv - GyartasiEv;
        }

        /*public int uzemanyag_felhasznalas()
        {
            (int megtettKm / 100) * uzemanyag_felhasznalas;
            return (megtettKm / 100) * UzemanyagFogyasztas;
        }


        public int atlagfogyasztas_kmre()
        {
            if (MegtettKm == 0)
            {
                return uzemanyagFogyasztas / 100;
            }
        }*/
    }
        
        
}
