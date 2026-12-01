using SistemAkademik.Models;

namespace SistemAkademik.Controllers;

public class NilaiController
{
    public static List<Nilai> ListNilai { get; } = new();

    public void MenuMahasiswa(string nim, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    public void MenuDosen(string nidnDosenPengajar, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    // KRS yang diterima membuat satu catatan Nilai dan menambah JumlahPeserta. Jika ditolak, jangan ubah keduanya.
    public bool AmbilKelas(string nim, string idKelasKuliah, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    public void TampilkanPeserta(string nidnDosenPengajar, string idKelasKuliah, string idSemesterAktif)
    {
        throw new NotImplementedException();
    }

    // Pengajar memperbarui nilai angka dan huruf pada catatan KRS peserta kelasnya.
    public bool SimpanNilai(string nidnDosenPengajar, string idKelasKuliah, string nim, string idSemesterAktif, double nilaiAngka)
    {
        throw new NotImplementedException();
    }

    public void TampilkanKhs(string nim, string idSemester)
    {
        throw new NotImplementedException();
    }

    // Kembalikan null jika semester ini belum memiliki SKS yang dinilai.
    public double? HitungIps(string nim, string idSemester)
    {
        throw new NotImplementedException();
    }

    // Kembalikan null jika belum ada SKS yang dinilai pada semester mana pun.
    public double? HitungIpk(string nim)
    {
        throw new NotImplementedException();
    }
}
