namespace PJATK_APBD_Cw8_s30662.DTOs;

public class GetPatientDto
{
    public String Pesel { get; set; }=String.Empty;
    public string FirstName { get; set; } =String.Empty;
    public string LastName { get; set; } =String.Empty;
    public int Age { get; set; }
    public string Sex { get; set; } = String.Empty;
    public IEnumerable<GetAdmissionDto> Admissions { get; set; } = [];
    public IEnumerable<GetBedAssignmentDto> BedAssignments { get; set; } = [];
}