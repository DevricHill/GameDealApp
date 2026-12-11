using System;
using System.Collections.Generic;
using System.Text;

namespace GameDealApp.Features.DTO
{
    public record GameCardsDto(
    int AppId,
    string Name,
    string HeaderImageUrl,
    decimal OriginalPrice,
    decimal FinalPrice,
    string DiscountPercentage,
    string SourceAttribution = "Steam"
    );

    public record GameDetailsDto(
        int AppId,
        string Name,
        string ShortDescription,
        string HeaderImageUrl,
        string Genres,
        string Categories,
        string? TrailerUrl,
        string ReleaseDate,
        string AgeRestriction,
        decimal CurrentPrice,
        bool HasTrailer,
        string TrailerName,
        string SourceAttribution = "Steam"
    );
}
