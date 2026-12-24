namespace API_project.DTOS.clinics
{
    public class UpdateClinicDto
    {
        public string Name { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
    }
}
