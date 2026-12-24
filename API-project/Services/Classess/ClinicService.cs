using AutoMapper;
using API_project.DTOS.clinics;
using API_project.Entities;
using API_project.Repositories.Interfaces;
using API_project.Services.Interfaces;

namespace API_project.Services.Classess
{
    public class ClinicService:IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository,IMapper mapper)
                {
            _clinicRepository = clinicRepository;
           _mapper = mapper;
        }

        public  async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto cto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = cto.IsActive;
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            //Validation=> Session 02
            var clinic = _mapper.Map<Clinic>(dto);
            await _clinicRepository.AddAsync(clinic, ct);
            return _mapper.Map<ClinicDto>(clinic);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            var result = await _clinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await _clinicRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            //Validation
            _mapper.Map(dto, clinic);
            var result = await _clinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}
