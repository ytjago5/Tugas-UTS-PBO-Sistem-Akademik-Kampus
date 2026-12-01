using System;
using System.Collections.Generic;
using System.Text;

namespace SistemAkademik.Models
{
    public class Nilai
    {
        public string Nim { get; set; }
        public string IdKelasKuliah { get; set; }
        public string KodeMataKuliah { get; set; }
        public string NamaMataKuliah { get; set; }
        public string SksMatakuliah { get; set; }
        public double? NilaiAngka { get; set; }
        public string NilaiHuruf { get; set; }
    }
}
