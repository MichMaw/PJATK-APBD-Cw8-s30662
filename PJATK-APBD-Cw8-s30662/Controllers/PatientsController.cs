using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s30662.Context;
using PJATK_APBD_Cw8_s30662.DTOs;
using PJATK_APBD_Cw8_s30662.Models;
using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s30662.Services;

namespace PJATK_APBD_Cw8_s30662.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        var result = await _patientService.GetPatientsAsync(search);
        return Ok(result);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed(
        string pesel,
        [FromBody] AssignBedDto dto)
    {
        try
        {
            var result = await _patientService.AssignBedAsync(pesel, dto);
            return Created("", result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}