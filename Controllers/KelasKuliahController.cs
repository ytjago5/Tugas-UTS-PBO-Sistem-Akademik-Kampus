using SistemAkademik.Models;

namespace SistemAkademik.Controllers;

public class KelasKuliahController
{
    public static List<KelasKuliah> ListKelasKuliah { get; } = new();

    public void MenuUtama(string kodeProdi, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    // Gunakan daftar kelas prodi pada semester aktif juga saat pengisian KRS.
    public void Tampilkan(string kodeProdi, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    public void Tambah(string kodeProdi, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    public void Ubah(string kodeProdi, string idSemesterAktif, string idKelasKuliah)
    {
        throw new NotImplementedException();
    }

    public void Hapus(string kodeProdi, string idSemesterAktif, string idKelasKuliah)
    {
        throw new NotImplementedException();
    }

    public void TampilkanKelasDosen(string nidnDosenPengajar, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }
}
