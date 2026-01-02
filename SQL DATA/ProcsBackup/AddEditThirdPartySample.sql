CREATE   PROCEDURE AddEditThirdPartySample
    @Id INT = NULL,
    @UserId VARCHAR(50),
    @Percantage INT,
    @Description NVARCHAR(250),
    @PartnerId INT,
    @StateId INT,
    @RegionId INT,
    @DistrictId INT,
    @CommunityId INT = NULL
AS
BEGIN
    DECLARE @ErrorMsg VARCHAR(256)
    DECLARE @SysCode VARCHAR(50)
    DECLARE @SysDetailCode VARCHAR(50)
    DECLARE @SystemCodeDetailId INT
    DECLARE @DataRequectCode VARCHAR(50)

    SET @SysCode = 'ThirdPartySampleStatus'
    SET @SysDetailCode = 'Pending'

    SELECT @SystemCodeDetailId = Id
    FROM SystemCodeDetailView
    WHERE ParentCode = @SysCode AND Code = @SysDetailCode

    IF NOT EXISTS (SELECT 1 FROM AspNetUsers WHERE Id = @UserId)
    BEGIN
        SET @ErrorMsg = 'Invalid User, Please ensure that the User account Provided has been registered in the USR system'
    END

    IF NOT EXISTS (SELECT 1 FROM Partners WHERE Id = @PartnerId)
    BEGIN
        SET @ErrorMsg = 'Invalid Partner, Please ensure that the Partner Provided has been registered in the USR system'
    END

    IF ISNULL(@ErrorMsg, '') <> ''
    BEGIN
        RAISERROR(@ErrorMsg, 16, 1)
        RETURN
    END

    BEGIN TRAN

    IF @Id IS NOT NULL
    BEGIN
      
        UPDATE ThirdPartySampleHeaders
        SET Percentage = @Percantage,
            Description = @Description,
            PartnerId = @PartnerId,
            StatusId = @SystemCodeDetailId,
            CreatedById = @UserId,
            CreatedOn = GETDATE()
        WHERE Id = @Id

        UPDATE ThirdPartySampleLocations
        SET CommunityId = @CommunityId,
            DistrictId = @DistrictId
        WHERE HeaderId = @Id
    END
    ELSE
    BEGIN
       
        INSERT INTO ThirdPartySampleHeaders (Percentage, Description, PartnerId, StatusId, CreatedById, CreatedOn)
        VALUES (@Percantage, @Description, @PartnerId, @SystemCodeDetailId, @UserId, GETDATE())

        SELECT @Id = SCOPE_IDENTITY()

        
        IF @DistrictId IS NOT NULL
                BEGIN
                INSERT INTO ThirdPartySampleLocations(HeaderId, CommunityId, DistrictId)
                SELECT @Id, CommunityId, DistrictId
                FROM GeoViewCommunity
                WHERE DistrictId = @DistrictId
        END
        ELSE IF @CommunityId IS NOT NULL
        BEGIN
            INSERT INTO ThirdPartySampleLocations (HeaderId, CommunityId, DistrictId)
             VALUES(@Id, @CommunityId, @DistrictId)
        END
        
    END

    IF @@ERROR > 0
    BEGIN
        ROLLBACK TRAN
    END
    ELSE
    BEGIN
        COMMIT TRAN
        SELECT @Id AS SampleId
    END
END
