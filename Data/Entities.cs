namespace SafeA.Data
{
    // Hastanın kimlik ve demografik bilgileri
    public class PatientProfile
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<ClinicalAssessment> Assessments { get; set; } = new List<ClinicalAssessment>();
    }

    // Muayene sırasında girilen klinik bulgular
    public class ClinicalAssessment
    {
        public int Id { get; set; }
        public int PatientProfileId { get; set; }
        public PatientProfile PatientProfile { get; set; }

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
        public DateTime AssessmentDate { get; set; } = DateTime.Now;

        public TreatmentPlan TreatmentPlan { get; set; }
    }

    // Kural motorunun ürettiği tedavi önerisi
    public class TreatmentPlan
    {
        public int Id { get; set; }
        public int ClinicalAssessmentId { get; set; }
        public ClinicalAssessment ClinicalAssessment { get; set; }

        public string RecommendedTreatment { get; set; }
        public string Status { get; set; } = "Planlama Aşamasında";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
