namespace PJATK_APBD_Cw8_s30662.DTOs;

public class GetRoomDto
{
    public String Id { get; set; }=String.Empty;
    public bool HasTv { get; set; }
    public GetWardDto Ward { get; set; }= null!;
}