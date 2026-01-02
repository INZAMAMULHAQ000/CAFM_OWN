using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CAFM.Application.DTOs.ContractDocument;
using CAFM.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAFM.API.Controllers
{
    public class ContractDocumentsController : BaseApiController
    {
        private readonly IContractDocumentService _service;

        public ContractDocumentsController(IContractDocumentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContractDocumentResponseDto>>> GetAll()
        {
            var contractDocuments = await _service.GetAllAsync();
            return Ok(contractDocuments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ContractDocumentResponseDto>> GetById(Guid id)
        {
            var contractDocument = await _service.GetByIdAsync(id);
            if (contractDocument == null) return NotFound();
            return Ok(contractDocument);
        }

        [HttpPost]
        public async Task<ActionResult<ContractDocumentResponseDto>> Create(CreateContractDocumentDto createDto)
        {
            try
            {
                var contractDocument = await _service.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = contractDocument.Id }, contractDocument);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateContractDocumentDto updateDto)
        {
            if (id != updateDto.Id) return BadRequest();
            try
            {
                await _service.UpdateAsync(updateDto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("contract/{contractId}")]
        public async Task<ActionResult<IEnumerable<ContractDocumentResponseDto>>> GetByContractId(Guid contractId)
        {
            var contractDocuments = await _service.GetByContractIdAsync(contractId);
            return Ok(contractDocuments);
        }

        [HttpPost("upload")]
        public async Task<ActionResult<string>> UploadDocument([FromQuery] Guid contractId, [FromQuery] string fileName, [FromQuery] string fileUrl)
        {
            try
            {
                var result = await _service.UploadDocumentAsync(contractId, fileName, fileUrl);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}