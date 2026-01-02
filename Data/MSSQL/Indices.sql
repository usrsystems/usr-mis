CREATE   NONCLUSTERED INDEX IX_CrfHouseholdMembers_[ImportId]   ON  CrfHouseholdMembers( [ImportId]) INCLUDE ( [ParentKey]) ;
CREATE   NONCLUSTERED INDEX IX_Households_[DistrictId]   ON  Households( [DistrictId]) INCLUDE ( [CommunityId]) ;
CREATE   NONCLUSTERED INDEX IX_Households_[DistrictId]   ON  Households( [DistrictId]) INCLUDE ( [StatusId]) ;
CREATE   NONCLUSTERED INDEX IX_Households_[StatusId], [TypeId]   ON  Households( [StatusId], [TypeId]) INCLUDE ( [DistrictId]) ;
CREATE   NONCLUSTERED INDEX IX_Households_[TypeId]   ON  Households( [TypeId]) INCLUDE ( [DistrictId], [StatusId]) ;