using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos
{
    public record UpdateGameDto(
        [Required][StringLength(50)] string Name,  // added validation to have name required
        [Required][StringLength(20)] string Genre,
        [Range(1, 100)] decimal Price,
        DateOnly ReleaseDate
    );
}