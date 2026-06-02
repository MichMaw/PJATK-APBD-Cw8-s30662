namespace PJATK_APBD_Cw8_s30662.Services;
using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s30662.Context;
using PJATK_APBD_Cw8_s30662.DTOs;
using PJATK_APBD_Cw8_s30662.Models;



public class PatientService : IPatientService
{
    private readonly _2019sbdContext _context;

    public PatientService(_2019sbdContext context)
    {
        _context = context;
    }

    public async Task<List<GetPatientDto>> GetPatientsAsync(string? search)
    {
        var query = _context.Patients
            .Include(p => p.Admissions)
                .ThenInclude(a => a.Ward)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.BedType)
            .Include(p => p.BedAssignments)
                .ThenInclude(ba => ba.Bed)
                    .ThenInclude(b => b.Room)
                        .ThenInclude(r => r.Ward)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, $"%{search}%") ||
                EF.Functions.Like(p.LastName, $"%{search}%"));
        }

        return await query.Select(p => new GetPatientDto
        {
            Pesel = p.Pesel,
            FirstName = p.FirstName,
            LastName = p.LastName,
            Age = p.Age,
            Sex = p.Sex ? "Male" : "Female",

            Admissions = p.Admissions.Select(a => new GetAdmissionDto
            {
                Id = a.Id,
                AdmissionDate = a.AdmissionDate,
                DischargeDate = a.DischargeDate,
                Ward = new GetWardDto
                {
                    Id = a.Ward.Id,
                    Name = a.Ward.Name,
                    Description = a.Ward.Description
                }
            }).ToList(),

            BedAssignments = p.BedAssignments.Select(ba => new GetBedAssignmentDto
            {
                Id = ba.Id,
                From = ba.From,
                To = ba.To,
                Bed = new GetBedDto
                {
                    Id = ba.BedId,
                    BedType = new GetBedTypeDto
                    {
                        Id = ba.Bed.BedType.Id,
                        Name = ba.Bed.BedType.Name,
                        Description = ba.Bed.BedType.Description
                    },
                    Room = new GetRoomDto
                    {
                        Id = ba.Bed.Room.Id,
                        HasTv = ba.Bed.Room.HasTv,
                        Ward = new GetWardDto
                        {
                            Id = ba.Bed.Room.Ward.Id,
                            Name = ba.Bed.Room.Ward.Name,
                            Description = ba.Bed.Room.Ward.Description
                        }
                    }
                }
            }).ToList()

        }).ToListAsync();
    }

    public async Task<object> AssignBedAsync(string pesel, AssignBedDto dto)
    {
        if (dto.To.HasValue && dto.To <= dto.From)
            throw new Exception("Data zakończenia musi być późniejsza niż data rozpoczęcia");

        if (!await _context.Patients.AnyAsync(p => p.Pesel == pesel))
            throw new Exception("Pacjent nie istnieje");

        var ward = await _context.Wards
            .FirstOrDefaultAsync(w => w.Name == dto.Ward);

        if (ward == null)
            throw new Exception("Ward nie istnieje");

        var bedType = await _context.BedTypes
            .FirstOrDefaultAsync(bt => bt.Name == dto.BedType);

        if (bedType == null)
            throw new Exception("Nie istnieje łóżko tego typu");

        var maxDate = new DateTime(9999, 12, 31);

        var bed = await _context.Beds
            .Where(b =>
                b.Room.WardId == ward.Id &&
                b.BedTypeId == bedType.Id)
            .FirstOrDefaultAsync(b =>
                !_context.BedAssignments
                    .Where(ba => ba.BedId == b.Id)
                    .Any(ba =>
                        dto.From < (ba.To ?? maxDate) &&
                        (dto.To ?? maxDate) > ba.From));

        if (bed == null)
            throw new Exception(
                $"Brak wolnych łóżek typu '{dto.BedType}' na oddziale '{dto.Ward}'.");

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = bed.Id,
            From = dto.From,
            To = dto.To
        };

        await _context.BedAssignments.AddAsync(assignment);
        await _context.SaveChangesAsync();

        return new
        {
            Message = "Pomyślnie przypisano łóżko pacjentowi.",
            AssignmentId = assignment.Id,
            AssignedBedId = assignment.BedId,
            RoomId = bed.RoomId,
            From = assignment.From,
            To = assignment.To
        };
    }
}