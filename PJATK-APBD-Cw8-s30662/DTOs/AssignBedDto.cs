namespace PJATK_APBD_Cw8_s30662.DTOs;

public class AssignBedDto
{
    public DateTime From { get; set; }
    public DateTime? To { get; set; }
    public String BedType { get; set; } = String.Empty;
    public String Ward { get; set; } = String.Empty;
}