using System;

namespace CAFM.Application.DTOs.Ppm
{
    public class CreatePpmChecklistItemDto
    {
        public string Description { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
    }
}
