using AutoMapper;
using CAFM.Application.DTOs.ComplaintComment;
using CAFM.Application.Interfaces.Services;
using CAFM.Domain.Entities;
using CAFM.Domain.Interfaces;

namespace CAFM.Application.Services
{
    public class ComplaintCommentService : IComplaintCommentService
    {
        private readonly IComplaintCommentRepository _repository;
        private readonly IMapper _mapper;

        public ComplaintCommentService(IComplaintCommentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ComplaintCommentResponseDto> AddCommentAsync(CreateComplaintCommentDto createDto)
        {
            var comment = _mapper.Map<ComplaintComment>(createDto);
            await _repository.AddAsync(comment);
            return _mapper.Map<ComplaintCommentResponseDto>(comment);
        }

        public async Task<IEnumerable<ComplaintCommentResponseDto>> GetCommentsByComplaintIdAsync(Guid complaintId)
        {
            var comments = await _repository.GetCommentsByComplaintIdAsync(complaintId);
            return _mapper.Map<IEnumerable<ComplaintCommentResponseDto>>(comments);
        }
    }
}
