namespace SistemAkademik.Models;

public class Mahasiswa
{
    public string Nim { get; set; } = string.Empty;
    public string NamaLengkap { get; set; } = string.Empty;
    public bool JenisKelamin { get; set; } 
    public string KodeProdi { get; set; } = string.Empty;
    public string NidnPembimbingAkademik { get; set; } = string.Empty;
}
