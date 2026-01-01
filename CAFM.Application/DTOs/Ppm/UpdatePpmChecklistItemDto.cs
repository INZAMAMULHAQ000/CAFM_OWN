using System;

namespace CAFM.Application.DTOs.Ppm
{
    public class UpdatePpmChecklistItemDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
    }
}
