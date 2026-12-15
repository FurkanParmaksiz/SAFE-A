namespace SafeA
{
    public class Patient
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public string MedicalHistory { get; set; }
        public string Allergy { get; set; }
        public string JawClass { get; set; }
        public string Anomalies { get; set; }
        public string Asymmetry { get; set; }
        public string Diastema { get; set; }
        public string OralHygiene { get; set; }
        public string SocialHistory { get; set; }
        public string ImpactedTooth { get; set; }
        public string TmjDysfunction { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public string Treatment { get; set; }
    }

    // Veritabanı yerine geçici bellek listesi
    public static class PatientRepository
    {
        public static List<Patient> Patients = new List<Patient>()
        {
            new Patient { FirstName = "Ayşe",   LastName = "Yılmaz", NationalId = "10234567890", Gender = "Kadın", Age = 54, Status = "Tedavide",            Treatment = "Zirkonyum Destekli Sabit Protez" },
            new Patient { FirstName = "Mehmet", LastName = "Demir",  NationalId = "20345678901", Gender = "Erkek", Age = 67, Status = "Planlama Aşamasında", Treatment = "Tam Protez" },
            new Patient { FirstName = "Fatma",  LastName = "Kaya",   NationalId = "30456789012", Gender = "Kadın", Age = 72, Status = "Tamamlandı",          Treatment = "Hareketli Bölümlü Protez" },
            new Patient { FirstName = "Ahmet",  LastName = "Çelik",  NationalId = "40567890123", Gender = "Erkek", Age = 45, Status = "Tedavide",            Treatment = "İmplant Destekli Protez" },
            new Patient { FirstName = "Zeynep", LastName = "Şahin",  NationalId = "50678901234", Gender = "Kadın", Age = 38, Status = "Planlama Aşamasında", Treatment = "Zirkonyum Destekli Sabit Protez" },
        };

        // Basit örnek kural motoru
        public static string SuggestTreatment(Patient p)
        {
            if (p.ImpactedTooth == "Var")
                return "Cerrahi Değerlendirme + İmplant Destekli Protez";
            if (p.OralHygiene == "Kötü")
                return "Hareketli Bölümlü Protez";
            if (p.Age >= 65)
                return "Tam Protez";
            return "Zirkonyum Destekli Sabit Protez";
        }
    }
}
