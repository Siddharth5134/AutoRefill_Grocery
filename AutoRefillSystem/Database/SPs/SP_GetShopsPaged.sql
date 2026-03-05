/* 
================================================================================
SERVER-SIDE PAGINATION FOR USER MANAGEMENT (SHOP OWNERS)
Supports Searching by Store, Owner, or Email
================================================================================
*/

IF OBJECT_ID('ars.SP_GetShopsPaged', 'P') IS NOT NULL DROP PROCEDURE ars.SP_GetShopsPaged;
GO

CREATE PROCEDURE ars.SP_GetShopsPaged
    @PageNumber INT = 1,
    @PageSize INT = 10,
    @SearchTerm NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Ensure valid pagination params
    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 SET @PageSize = 10;

    -- Calculate total records for the given filters
    DECLARE @TotalEntries INT;
    SELECT @TotalEntries = COUNT(*) 
    FROM ars.Shop s
    WHERE (@SearchTerm IS NULL 
           OR s.VShopName LIKE '%' + @SearchTerm + '%' 
           OR s.VOwnerName LIKE '%' + @SearchTerm + '%'
           OR s.VEmail LIKE '%' + @SearchTerm + '%');

    -- Return the paged subset with TotalCount column
    SELECT 
        s.*, 
        @TotalEntries AS TotalCount
    FROM ars.Shop s
    WHERE (@SearchTerm IS NULL 
           OR s.VShopName LIKE '%' + @SearchTerm + '%' 
           OR s.VOwnerName LIKE '%' + @SearchTerm + '%'
           OR s.VEmail LIKE '%' + @SearchTerm + '%')
    ORDER BY s.IShopID DESC -- Newest first
    OFFSET (@PageNumber - 1) * @PageSize ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END
GO
