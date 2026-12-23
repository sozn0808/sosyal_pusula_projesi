using System;
using System.Collections.Generic;

namespace sosyal_pusula_sınıflar
{
    public static class DegerlendirmeSistemi
    {
        public static Ogretmen? AktifOgretmen { get; set; }
        public static Veli? AktifVeli { get; set; }

        public static List<int> Test1Puanlari { get; set; } = new List<int>();
        public static List<int> Test2Puanlari { get; set; } = new List<int>();

        public static double Test1Ortalama()
        {
            if (Test1Puanlari.Count == 0)
            {
                return 0;
            }

            int toplam = 0;
            foreach (int p in Test1Puanlari)
            {
                toplam += p;
            }
            return (double)toplam / Test1Puanlari.Count;
        }
        public static double Test2Ortalama()
        {
            if (Test2Puanlari.Count == 0)
            {
                return 0;
            }

            int toplam = 0;
            foreach (int p in Test2Puanlari)
            {
                toplam += p;
            }
            return (double)toplam / Test2Puanlari.Count;
        }
        public static double OrtalamaHesapla()
        {
            int toplam = 0;
            int adet = Test1Puanlari.Count + Test2Puanlari.Count;

            if (adet == 0)
            {
                return 0;
            }
            foreach (int puan in Test1Puanlari)
            {
                toplam += puan;
            }
            foreach (int puan in Test2Puanlari)
            {
                toplam += puan;
            }

            return (double)toplam / adet;
        }
    }
}
