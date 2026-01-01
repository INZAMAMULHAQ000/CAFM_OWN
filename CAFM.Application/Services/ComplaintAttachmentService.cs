using AutoMapper;
using CAFM.Application.DTOs.ComplaintAttachment;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ComplaintAttachmentService : IComplaintAttachmentService
    {
        private readonly IComplaintAttachmentRepository _repository;
        private readonly IMapper _mapper;

        public ComplaintAttachmentService(IComplaintAttachmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ComplaintAttachmentResponseDto> AddAttachmentAsync(CreateComplaintAttachmentDto createDto)
        {
            var attachment = _mapper.Map<ComplaintAttachment>(createDto);
            await _repository.AddAsync(attachment);
            return _mapper.Map<ComplaintAttachmentResponseDto>(attachment);
        }

        public async Task<IEnumerable<ComplaintAttachmentResponseDto>> GetAttachmentsByComplaintIdAsync(Guid complaintId)
        {
            var attachments = await _repository.GetAttachmentsByComplaintIdAsync(complaintId);
            return _mapper.Map<IEnumerable<ComplaintAttachmentResponseDto>>(attachments);
        }
    }
}
