namespace API_project.Entities
{
    public enum DoctorTitle
    {
        Resident = 1,
        Specialist = 2,
        Consultant = 3,
        Professor = 4
    }
    public class Doctor : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public int ClinicId { get; set; }
       
    }
}
