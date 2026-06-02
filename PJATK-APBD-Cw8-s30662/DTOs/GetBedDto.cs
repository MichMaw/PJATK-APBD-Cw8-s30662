namespace PJATK_APBD_Cw8_s30662.DTOs;

public class GetBedDto
{
    public int Id { get; set; }
    public GetBedTypeDto BedType { get; set; }= null!;
    public GetRoomDto Room { get; set; }= null!;
}