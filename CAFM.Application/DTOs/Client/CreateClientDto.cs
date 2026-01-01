using System.ComponentModel.DataAnnotations;

namespace CAFM.Application.DTOs.Client
{
    public class CreateClientDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;
    }
}
