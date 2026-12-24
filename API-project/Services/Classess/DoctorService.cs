using AutoMapper;
using API_project.DTOS.doctors;
using API_project.Entities;
using API_project.Repositories.Interfaces;
using API_project.Services.Interfaces;

namespace API_project.Services.Classess
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = _mapper.Map<Doctor>(dto);
            await _doctorRepository.AddAsync(doctor, ct);
            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            return doctor is null ? null : _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;
            _mapper.Map(dto, doctor);
            return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
        }
    }
}
