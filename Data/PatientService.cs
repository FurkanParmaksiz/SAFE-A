using Microsoft.EntityFrameworkCore;

namespace SafeA.Data
{
    // Formlar veritabanına doğrudan değil, bu sınıf üzerinden erişir
    public static class PatientService
    {
        // Uygulama açılışında çağrılır: tabloları oluşturur, boşsa örnek verileri ekler
        public static void Initialize()
        {
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                if (!db.PatientProfiles.Any())
                {
                    foreach (Patient p in PatientRepository.Patients)
                        AddNewRecord(db, p);
                    db.SaveChanges();
                }
            }
        }

        // Yeni muayene kaydı. TC zaten varsa hastanın bilgileri güncellenir ve yeni muayene eklenir.
        // Geriye hastanın daha önce kayıtlı olup olmadığını döner.
        public static bool SavePatient(Patient patient)
        {
            using (var db = new AppDbContext())
            {
                PatientProfile existing = db.PatientProfiles.FirstOrDefault(x => x.NationalId == patient.NationalId);

                if (existing == null)
                {
                    AddNewRecord(db, patient);
                }
                else
                {
                    existing.FirstName = patient.FirstName;
                    existing.LastName = patient.LastName;
                    existing.Gender = patient.Gender;
                    existing.Age = patient.Age;
                    existing.Assessments.Add(CreateAssessment(patient));
                }

                db.SaveChanges();
                return existing != null;
            }
        }

        // Her hastayı en son muayenesi ve tedavi planıyla birlikte döner
        public static List<Patient> GetAllPatients()
        {
            using (var db = new AppDbContext())
            {
                var profiles = db.PatientProfiles
                    .AsNoTracking()
                    .Include(p => p.Assessments)
                        .ThenInclude(a => a.TreatmentPlan)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToList();

                return profiles.Select(ToPatient).ToList();
            }
        }

        // Filtreleme bellekte yapılır; Türkçe büyük/küçük harf (İ/ı) karşılaştırması doğru çalışsın diye
        public static List<Patient> SearchPatients(string nationalId, string lastName, string status)
        {
            var tr = new System.Globalization.CultureInfo("tr-TR");
            string last = (lastName ?? "").Trim().ToLower(tr);
            string id = (nationalId ?? "").Trim();

            return GetAllPatients().Where(p =>
                (id == "" || p.NationalId.Contains(id)) &&
                (last == "" || p.LastName.ToLower(tr).Contains(last)) &&
                (status == "Tümü" || p.Status == status)
            ).ToList();
        }

        // ---------------- yardımcı metotlar ----------------

        private static void AddNewRecord(AppDbContext db, Patient p)
        {
            var profile = new PatientProfile
            {
                FirstName = p.FirstName,
                LastName = p.LastName,
                NationalId = p.NationalId,
                Gender = p.Gender,
                Age = p.Age
            };
            profile.Assessments.Add(CreateAssessment(p));
            db.PatientProfiles.Add(profile);
        }

        private static ClinicalAssessment CreateAssessment(Patient p)
        {
            return new ClinicalAssessment
            {
                MedicalHistory = p.MedicalHistory,
                Allergy = p.Allergy,
                JawClass = p.JawClass,
                Anomalies = p.Anomalies,
                Asymmetry = p.Asymmetry,
                Diastema = p.Diastema,
                OralHygiene = p.OralHygiene,
                SocialHistory = p.SocialHistory,
                ImpactedTooth = p.ImpactedTooth,
                TmjDysfunction = p.TmjDysfunction,
                Notes = p.Notes,
                TreatmentPlan = new TreatmentPlan
                {
                    RecommendedTreatment = p.Treatment,
                    Status = p.Status ?? "Planlama Aşamasında"
                }
            };
        }

        // Veritabanı nesnelerini formların kullandığı Patient modeline çevirir
        private static Patient ToPatient(PatientProfile profile)
        {
            ClinicalAssessment last = profile.Assessments
                .OrderByDescending(a => a.AssessmentDate)
                .FirstOrDefault();

            return new Patient
            {
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                NationalId = profile.NationalId,
                Gender = profile.Gender,
                Age = profile.Age,
                MedicalHistory = last?.MedicalHistory,
                Allergy = last?.Allergy,
                JawClass = last?.JawClass,
                Anomalies = last?.Anomalies,
                Asymmetry = last?.Asymmetry,
                Diastema = last?.Diastema,
                OralHygiene = last?.OralHygiene,
                SocialHistory = last?.SocialHistory,
                ImpactedTooth = last?.ImpactedTooth,
                TmjDysfunction = last?.TmjDysfunction,
                Notes = last?.Notes,
                Status = last?.TreatmentPlan?.Status ?? "Planlama Aşamasında",
                Treatment = last?.TreatmentPlan?.RecommendedTreatment ?? "-"
            };
        }
    }
}
