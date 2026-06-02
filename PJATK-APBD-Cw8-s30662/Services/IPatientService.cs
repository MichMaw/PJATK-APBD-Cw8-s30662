using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s30662.DTOs;

namespace PJATK_APBD_Cw8_s30662.Services;

public interface IPatientService
{
    public Task<List<GetPatientDto>> GetPatientsAsync([FromQuery] string? search);
    public Task<object> AssignBedAsync(String pesel, [FromBody] AssignBedDto dto);
}