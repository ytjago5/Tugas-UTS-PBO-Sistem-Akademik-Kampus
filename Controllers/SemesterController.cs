using SistemAkademik.Models;

namespace SistemAkademik.Controllers;

public class SemesterController
{
    public static List<Semester> ListSemester { get; } = new();

    public void MenuUtama()
    {
        throw new NotImplementedException();
    }

    public void Tampilkan()
    {
        throw new NotImplementedException();
    }

    public void Tambah()
    {
        throw new NotImplementedException();
    }

    public void Ubah(string idSemester)
    {
        throw new NotImplementedException();
    }

    // Semester yang masih dipakai kelas tidak dapat dihapus.
    public void Hapus(string idSemester)
    {
        throw new NotImplementedException();
    }

    // Pilih ID dari daftar semester terdaftar untuk digunakan selama sesi aplikasi.
    public string PilihSemesterAktif()
    {
        throw new NotImplementedException();
    }
}
