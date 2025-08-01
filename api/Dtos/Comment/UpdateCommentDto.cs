using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Commemt
{

    public class UpdateCommentDto
    {

        [Required]
        [MinLength(5, ErrorMessage = "Title must ne atleast 5 chrachters")]
        [MaxLength(255, ErrorMessage = "max length is 255 charecter")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MinLength(5, ErrorMessage = "Title Content ne atleast 5 chrachters")]
        [MaxLength(255, ErrorMessage = "Content max length is 255 charecter")]
        public string Content { get; set; } = string.Empty;
        
    }

}