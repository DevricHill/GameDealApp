namespace GameDealApp.Features.DTO
{
    public record DealDto
    (
        List<GameDealsDto>? Deals,
        GameDealsDetailsDto? Details,
        List<GameDealsStoresDto>? Stores
    );

    public record GameDealsDetailsDto(
       string GameId,
       string Title,
       string SteamId,
       string ThumbnailUrl,
       decimal? CheapestPriceEver,
       DateTimeOffset? CheapestPriceDate,
       List<StoreDealDto> Deals
   );

    public record GameDealsDto(
        string GameId,
        int SteamId,
        string Cheapest,
        string ExternalName,
        string InternalName,
        string HeaderImage,
        string CheapestId
        );

    public record StoreMixDetailDto
    (
        StoreDealDto StoreMeta,
        GameDealsStoresDto StoreInfo,
        string LogoUrl
    );

    public record StoreDealDto(
        int StoreId,
        string DealId,
        decimal Price,
        decimal RetailPrice,
        decimal Savings
    );

    public record GameDealsStoresDto
    (
        int StoreId,
        string StoreName,
        int IsActive,
        StoreImagesDto Images
    );

    public record StoreImagesDto
    (
        string Banner,
        string Logo,
        string Icon 
    );
}
