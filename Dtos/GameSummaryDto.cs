using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GameStore.Api.Dtos
{   
     // define all the properties we want to send the client
    public record GameSummaryDto(
        int Id, 
        string Name, 
        string Genre, 
        decimal Price, 
        DateOnly ReleaseDate
    );
}