using System;
using System.Collections.Generic;
using System.Text;

namespace SistemAkademik.Models
{
    public class KelasKuliah
    {
        public string IdKelasKuliah { get; set; }
        public string IdSemester { get; set; }
        public string KodeMataKuliah { get; set; }
        public string NamaKelas { get; set; }
        public string NidnDosenPengajar { get; set; }
        public int Kapasitas { get; set; }
        public int JumlahPeserta { get; set; }
    }
}
