using System.Linq;
using System.Threading.Tasks;
using USR.Business.Models;

namespace USR.Web.Controllers
{
    [AllowAnonymous]
    public class DataController : Controller
    {
        protected readonly IGenericService GenericService;
        

        private readonly ApplicationDbContext _context;

        public DataController(IGenericService genericService, ApplicationDbContext context)
        {
            GenericService = genericService;
            _context = context;
        }

        private bool ValidateStrings(string[] strings)
        {
            return strings.All(s => !string.IsNullOrEmpty(s) && s != "[]");
        }

        [HttpGet]
        [Route("data/GetRegions/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetRegions(int id, string accessLevel)
        {
            var data = await _context.Regions.OrderBy(i => i.Name)
                .Where(i => i.StateId == id)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();
            return Json(data);
        }
        [HttpGet]
        [Route("data/GetPerformanceDevices")]
        public async Task<JsonResult> GetPerformanceDevices()
        {
            var deviceHouseholdCounts = _context.Households
                .GroupBy(h => h.DeviceId)
                .Select(g => new
                {
                    DeviceId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            var total = deviceHouseholdCounts.Sum(x => x.Total);

            var devices = _context.Devices
                .Select(s => new
                {
                    id = s.Id,
                    name = s.Name
                })
                .ToList();

            var result = devices
                .GroupJoin(deviceHouseholdCounts, s => s.id, h => h.DeviceId,
                    (s, g) => new {
                        s.id,
                        s.name,
                        total = g.FirstOrDefault()?.Total ?? 0,
                        percent = total > 0 ? Math.Round((double)(g.FirstOrDefault()?.Total ?? 0) / total * 100, 2) : 0
                    })
                .ToList();

            return Json(result);
        }
        [HttpGet]
        [Route("data/GetEnumeratorMovement/{enumeratorId}/{deviceid}")]
        public async Task<IActionResult> GetEnumeratorRoute(int? enumeratorId,int? deviceid)
        {
            var parameters = new
            {
                EnumeratorId = enumeratorId,
                DeviceId = deviceid
            };

            var response = await GenericService.QueryAsync<EnumeratorMovement>("GetEnumeratorMovements", parameters, commandTimeout: 0);
            if (response.Code == 200)
            {
                return Ok(response.Data);
            }
            else
            {
                return Ok();
            }
        }

        [Route("data/GetHouseholdCoordinates")]
        public async Task<IActionResult> GetHouseholdCoordinates()
        {
            var rawPoints = await _context.Households
            .Select(h => new {
                h.GpsLatitude,
                h.GpsLongitude,
                h.SurveyDate
            })
            .ToListAsync();


            return Ok(rawPoints);
        }


        [HttpGet]
        [Route("data/GetEnumeratorPerformance")]
        public async Task<JsonResult> GetEnumeratorPerformance()
        {
            var enumeratorHouseholdCounts = _context.Households
                .GroupBy(h => h.EnumeratorId)
                .Select(g => new
                {
                    EnumeratorId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            var total = enumeratorHouseholdCounts.Sum(x => x.Total);

            var enumerators = _context.Enumerators
                .Select(s => new
                {
                    id = s.Id,
                    name = $"{s.FirstName} {s.MiddleName} {s.LastName}" 
                })
                .ToList();

            var result = enumerators
                .GroupJoin(enumeratorHouseholdCounts, s => s.id, h => h.EnumeratorId,
                    (s, g) => new {
                        s.id,
                        s.name,
                        total = g.FirstOrDefault()?.Total ?? 0,
                        percent = total > 0 ? Math.Round((double)(g.FirstOrDefault()?.Total ?? 0) / total * 100, 2) : 0
                    })
                .ToList();

            return Json(result);
        }
        [HttpGet]
        [Route("data/GetRegistrationClusters")]
        public async Task<JsonResult> GetRegistrationClusters()
        {
                var householdsPerCommunity = _context.Households
                    .GroupBy(h => h.CommunityId)
                    .Select(g => new
                    {
                        CommunityId = g.Key,
                        Total = g.Count()
                    })
                    .ToList();

            var total = householdsPerCommunity.Sum(x => x.Total);

              var clusterCommunities = _context.ClusterCommunities
               .ToList(); // ClusterId, CommunityId

            var clusters = _context.Clusters
             .ToList(); // Id, ClusterName

            // Join Community -> Cluster and aggregate totals
            var clusterResults = clusters
                .Select(c => new
                {
                    id = c.Id,
                    name = c.ClusterName,
                    total = clusterCommunities
                        .Where(cc => cc.ClusterId == c.Id)
                        .Join(householdsPerCommunity,
                              cc => cc.CommunityId,
                              h => h.CommunityId,
                              (cc, h) => h.Total)
                        .Sum(),
                })
                .Select(x => new
                {
                    x.id,
                    x.name,
                    x.total,
                    percent = total > 0 ? Math.Round((double)x.total / total * 100, 2) : 0
                })
                .ToList();

            return Json(clusterResults);
        }



        [HttpGet]
        [Route("data/GetSupervisorPerformance")]
        public async Task<JsonResult> GetSupervisorPerformance()
        {
            var supervisorHouseholdCounts = _context.Households
                .GroupBy(h => h.SupervisorId)
                .Select(g => new
                {
                    SupervisorId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            var total = supervisorHouseholdCounts.Sum(x => x.Total);

            var supervisors = _context.Enumerators.Include(c=>c.UserType).Where(x=>x.UserType.Code== "Supervisors")
                .Select(s => new
                {
                    id = s.Id,
                    name = $"{s.FirstName} {s.MiddleName} {s.LastName}"
                })
                .ToList();

            var result = supervisors
                .GroupJoin(supervisorHouseholdCounts, s => s.id, h => h.SupervisorId,
                    (s, g) => new {
                        s.id,
                        s.name,
                        total = g.FirstOrDefault()?.Total ?? 0,
                        percent = total > 0 ? Math.Round((double)(g.FirstOrDefault()?.Total ?? 0) / total * 100, 2) : 0
                    })
                .ToList();

            return Json(result);
        }



        [HttpGet]
        [Route("data/GetPerformanceStates")]
        public JsonResult GetStates()
        {
            var stateHouseholdCounts = _context.Households
                .GroupBy(h => h.Community.District.Region.StateId)
                .Select(g => new
                {
                    StateId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            var total = stateHouseholdCounts.Sum(x => x.Total);

            var states = _context.States
                .Select(s => new
                {
                    id = s.Id,
                    name = s.Name
                })
                .ToList();

            var result = states
                .GroupJoin(stateHouseholdCounts, s => s.id, h => h.StateId,
                    (s, g) => new {
                        s.id,
                        s.name,
                        total = g.FirstOrDefault()?.Total ?? 0,
                        percent = total > 0 ? Math.Round((double)(g.FirstOrDefault()?.Total ?? 0) / total * 100, 2) : 0
                    })
                .ToList();

            return Json(result);
        }


        [HttpGet]
        [Route("data/GetClusterStates/{id}")]
        public async Task<JsonResult> GetClusterStates(int id)
        {
            var parameterList = new
            {
                ClusterId = id
            };

            var clusterstates = await GenericService.QueryAsync<DashboardRegistrationsByClusterStates>("GetClusterStatesRegistrationDashaboard", parameterList, 0);
            if (clusterstates.Code == 200)
            {
                var grouped = clusterstates.Data
                    .GroupBy(c => new { c.StateId, c.StateName })
                    .Select(g => new
                    {
                        StateId = g.Key.StateId,
                        StateName = g.Key.StateName,
                        TotalHouseholds = g.First().TotalHouseholds,
                        TotalPopulation = g.First().TotalPopulation,
                        AverageHouseholdSize = g.First().AverageHouseholdSize,
                        AverageHouseholdsPerDay = g.First().AverageHouseholdsPerDay,
                        PendingRegistration = g.First().PendingRegistration,
                        AvgHouseholdsCoverage= g.First().AvgHouseholdsCoverage,
                        TotalTodayForms = g.First().TotalTodayForms,
                        Districts = g.Select(s => new
                        {
                            DistrictName = s.DistrictName,
                            TotalHouseholds = s.TotalHouseholds,
                            TotalPopulation = s.TotalPopulation,
                            AverageHouseholdSize = s.AverageHouseholdSize,
                            AverageHouseholdsPerDay = s.AverageHouseholdsPerDay
                        }).ToList()
                    }).ToList();

                return Json(grouped);
            }
            else
            {
                return Json("[]");
            }
          
        }

        [HttpGet]
        [Route("data/GetQAClusterStates/{id}")]
        public async Task<JsonResult> GetQAClusterStates(int id)
        {
            var result = await _context.ThirdPartyClusterStatesDashboardView.Where(x => x.ClusterId == id).ToListAsync();

            return Json(result);
        }


        [HttpGet]
        [Route("data/GetClusterDistricts/{id}")]
        public async Task<JsonResult> GetClusterDistricts(int id)
        {
            var parameterList = new
            {
                StateId = id
            };

            var clusterdistricts = await GenericService.QueryAsync<DashboardRegistrationsByClusterDistricts>("GetClusterDistrictsRegistrationDashaboard", parameterList, 0);
            if (clusterdistricts.Code == 200)
            {
                var grouped = clusterdistricts.Data
                    .GroupBy(c => new { c.DistrictId, c.DistrictName })
                    .Select(g => new
                    {
                        DistrictId = g.Key.DistrictId,
                        DistrictName = g.Key.DistrictName,
                        TotalHouseholds = g.First().TotalHouseholds,
                        TotalPopulation = g.First().TotalPopulation,
                        AverageHouseholdSize = g.First().AverageHouseholdSize,
                        AverageHouseholdsPerDay = g.First().AverageHouseholdsPerDay,
                        PendingRegistration = g.First().PendingRegistration,
                        AvgHouseholdsCoverage = g.First().AvgHouseholdsCoverage,
                        TotalTodayForms = g.First().TotalTodayForms,
                        EnumerationAreas = g.Select(s => new
                        {
                            EnumerationAreaName = s.EnumerationAreaName,
                            TotalHouseholds = s.TotalHouseholds,
                            TotalPopulation = s.TotalPopulation,
                            AverageHouseholdSize = s.AverageHouseholdSize,
                            AverageHouseholdsPerDay = s.AverageHouseholdsPerDay,
                            PendingRegistration = s.PendingRegistration,
                            TotalTodayForms = s.TotalTodayForms,
                        }).ToList()
                    }).ToList();

                return Json(grouped);
            }
            else
            {
                return Json("[]");
            }
        }

        [HttpGet]
        [Route("data/GetQAClusterDistricts/{id}")]
        public async Task<JsonResult> GetQAClusterDistricts(int id)
        {
            var result = await _context.ThirdPartyClustersDistrictsDashboardView.Where(x => x.StateId == id).ToListAsync();

            return Json(result);
        }

        [HttpGet]
        [Route("data/GetClusterEnumerationAreas/{id}")]
        public async Task<JsonResult> GetClusterEnumerationAreas(int id)
        {

            var parameterList = new
            {
                DistrictId = id
            };

            var clusterenuemrationAreas = await GenericService.QueryAsync<DashboardRegistrationsByClusterEnumerationArea>("GetClusterEnumerationAreasRegistrationDashaboard", parameterList, 0);
            if (clusterenuemrationAreas.Code == 200)
            {
                var grouped = clusterenuemrationAreas.Data
                    .GroupBy(c => new { c.EnumerationAreaId, c.EnumerationAreaName })
                    .Select(g => new
                    {
                        EnumerationAreaId = g.Key.EnumerationAreaId,
                        EnumerationAreaName = g.Key.EnumerationAreaName,
                        TotalHouseholds = g.First().TotalHouseholds,
                        TotalPopulation = g.First().TotalPopulation,
                        AverageHouseholdSize = g.First().AverageHouseholdSize,
                        AverageHouseholdsPerDay = g.First().AverageHouseholdsPerDay,
                        PendingRegistration = g.First().PendingRegistration,
                        TotalTodayForms = g.First().TotalTodayForms,
                        AvgHouseholdsCoverage = g.First().AvgHouseholdsCoverage,
                        Teams = g.Select(s => new
                        {
                            TeamName = s.TeamName,
                            TotalHouseholds = s.TotalHouseholds,
                            TotalPopulation = s.TotalPopulation,
                            AverageHouseholdSize = s.AverageHouseholdSize,
                            AverageHouseholdsPerDay = s.AverageHouseholdsPerDay
                        }).ToList()
                    }).ToList();

                return Json(grouped);
            }
            else
            {
                return Json("[]");
            }
        }

        [HttpGet]
        [Route("data/GetQAClusterEnumerationAreas/{id}")]
        public async Task<JsonResult> GetQAClusterEnumerationAreas(int id)
        {
            var result = await _context.ThirdPartyClustersEnumerationAreaDashboardView.Where(x => x.DistrictId == id).ToListAsync();

            return Json(result);
        }

        [HttpGet]
        [Route("data/GetClusterEnumerationTeams/{id}")]
        public async Task<JsonResult> GetClusterEnumerationTeams(int id)
        {
            var parameterList = new
            {
                EnumerationAreaId = id
            };

            var clusterenuemrationAreaTeams = await GenericService.QueryAsync<DashboardRegistrationsByClusterEnumerationAreaTeam>("GetClusterEnumerationAreaTeamRegistrationDashaboard", parameterList, 0);
            if (clusterenuemrationAreaTeams.Code == 200)
            {
                var grouped = clusterenuemrationAreaTeams.Data
                    .GroupBy(c => new { c.TeamId, c.TeamName })
                    .Select(g => new
                    {
                        TeamId = g.Key.TeamId,
                        TeamName = g.Key.TeamName,
                        TotalHouseholds = g.First().TotalHouseholds,
                        TotalPopulation = g.First().TotalPopulation,
                        AverageHouseholdSize = g.First().AverageHouseholdSize,
                        AverageHouseholdsPerDay = g.First().AverageHouseholdsPerDay,
                        TotalTodayForms = g.First().TotalTodayForms,
                        AvgHouseholdsCoverage = g.First().AvgHouseholdsCoverage,
                        TeamMembers = g.Select(s => new
                        {
                            EnumeratorName = s.EnumeratorName,
                            TotalHouseholds = s.TotalHouseholds,
                            TotalPopulation = s.TotalPopulation,
                            AverageHouseholdSize = s.AverageHouseholdSize,
                            AverageHouseholdsPerDay = s.AverageHouseholdsPerDay,
                            TotalTodayForms = s.TotalTodayForms,
                        }).ToList()
                    }).ToList();

                return Json(grouped);
            }
            else
            {
                return Json("[]");
            }
        }

        [HttpGet]
        [Route("data/GetQAClusterEnumerationTeams/{id}")]
        public async Task<JsonResult> GetQAClusterEnumerationTeams(int id)
        {
            var result = await _context.ThirdPartyClustersEnumerationTeamDashboardView.Where(x => x.EnumerationAreaId == id).ToListAsync();

            return Json(result);
        }


        [HttpGet]
        [Route("data/GetClusterEnumerationTeamMembers/{id}")]
        public async Task<JsonResult> GetClusterEnumerationTeamMembers(int id)
        {      
            
               var parameterList = new
                {
                   TeamId = id
                };

                var clusterenuemrationAreaTeammembers = await GenericService.QueryAsync<DashboardRegistrationsByClusterEnumerationAreaTeamMembers>("GetClusterEnumerationTeamMembersRegistrationDashaboard", parameterList, 0);
                if (clusterenuemrationAreaTeammembers.Code == 200)
                {
                    return Json(clusterenuemrationAreaTeammembers.Data);
                }
                else
                {
                    return Json("[]");
                };
        }

        [HttpGet]
        [Route("data/GetQAClusterEnumerationTeamMembers/{id}")]
        public async Task<JsonResult> GetQAClusterEnumerationTeamMembers(int id)
        {
            var result = await _context.ThirdPartyClustersEnumerationTeamMembersDashboardView.Where(x => x.TeamId == id).ToListAsync();

            return Json(result);
        }

        [HttpGet]
        [Route("data/GetPerformanceCommunities/{id}")]
        public JsonResult GetCommunities(int id)
        {
            // Step 1: Group household counts by CommunityId
            var householdCountsByCommunity = _context.Households
                .Where(h => h.Community.DistrictId == id)
                .GroupBy(h => h.CommunityId)
                .Select(g => new {
                    CommunityId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            var total = householdCountsByCommunity.Sum(x => x.Total);

            // Step 2: Get communities metadata
            var communities = _context.Communities
                .Where(c => c.DistrictId == id)
                .Select(c => new {
                    id = c.Id,
                    name = c.Name
                })
                .ToList();

            // Step 3: Merge and compute percentage
            var result = communities
                .GroupJoin(
                    householdCountsByCommunity,
                    c => c.id,
                    h => h.CommunityId,
                    (c, hGroup) =>
                    {
                        var count = hGroup.FirstOrDefault()?.Total ?? 0;
                        return new
                        {
                            c.id,
                            c.name,
                            total = count,
                            percent = total > 0 ? Math.Round((double)count / total * 100, 2) : 0
                        };
                    })
                .ToList();

            return Json(result);
        }

      

        [HttpGet]
        [Route("data/GetPerformanceEnumerators/{id}")]
        public JsonResult GetPerformanceEnumerators(int id)
        {
            // Step 1: Get household count per enumerator (just once)
            var householdCountsByEnumerator = _context.Households
                .Where(h => h.CommunityId == id)
                .GroupBy(h => h.EnumeratorId)
                .Select(g => new {
                    EnumeratorId = g.Key,
                    Total = g.Count()
                })
                .ToList();

            // Step 2: Get enumerators in the community
            var enumerators = _context.Enumerators
                .Where(e => e.RegistrationCentre.CommunityId == id)
                .Select(e => new {
                    id = e.Id,
                    name = e.FullName
                })
                .ToList();

            // Step 3: Join to attach counts
            var result = enumerators
                .GroupJoin(
                    householdCountsByEnumerator,
                    e => e.id,
                    h => h.EnumeratorId,
                    (e, hGroup) =>
                    {
                        var count = hGroup.FirstOrDefault()?.Total ?? 0;
                        return new
                        {
                            name = e.name,
                            total = count
                        };
                    })
                .ToList();

            return Json(result);
        }

        [HttpGet]
        [Route("data/GetMultipleRegions/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetMultipleRegions(string id, string accessLevel)
        {
            
            if (string.IsNullOrEmpty(id) || id == "[]") return Json(new { });
            var parts = id.Trim('[', ']').Split(',');
            var intArray = parts.Select(int.Parse).ToList();

            var data = await _context.Regions.OrderBy(i => i.Name)
                .Where(i => intArray.Contains((int)i.StateId))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetDistricts/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetDistricts(int id, string accessLevel)
        {
            var data = await _context.Districts.OrderBy(i => i.Name).Where(i => i.RegionId == id).Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetMultipleDistricts/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetMultipleDistricts(string id, string accessLevel)
        {
            if (String.IsNullOrEmpty(id) || id== "[]") return Json(new { });
            var parts = id.Trim('[', ']').Split(',');
            var intArray = parts.Select(int.Parse).ToList();

            var data = await _context.Districts.OrderBy(i => i.Name).Where(i => intArray.Contains((int)i.RegionId))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();
            return Json(data);
        }


        [HttpGet]
        [Route("data/GetMultipleDistrictsByState/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetMultipleDistrictsByState(string id, string accessLevel)
        {
            if (String.IsNullOrEmpty(id) || id == "[]") return Json(new { });
            var parts = id.Trim('[', ']').Split(',');
            var intArray = parts.Select(int.Parse).ToList();

            var data = await _context.Districts.OrderBy(i => i.Name).Where(i => intArray.Contains((int)i.Region.StateId))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetDistrictsByState/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetDistrictsByState(int id, string accessLevel)
        {
            var data = await _context.Districts.OrderBy(i => i.Name).Where(i => i.Region.StateId == id).Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();
            return Json(data);
        }


        [HttpGet]
        [Route("data/GetMultipleCommunities/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetMultipleCommunities(string id, string accessLevel)
        {
            if (String.IsNullOrEmpty(id) || id == "[]") return Json(new { });
            var parts = id.Trim('[', ']').Split(',');
            //check empty array
            if (parts.Length != 0)
            {
                var intArray = parts.Select(int.Parse).ToList();

                var data = await _context.Communities.OrderBy(i => i.Name).Where(i => intArray.Contains((int)i.DistrictId))
                    .Select(x => new
                    {
                        id = x.Id,
                        name = x.Name
                    }).ToListAsync();
                return Json(data);
            }
            else
            {
                return Json("");
            }
        }

        [HttpGet]
        [Route("data/GetMultipleCommunitiesGrouped/{id}/{accessLevel?}")]
        public async Task<JsonResult> GetMultipleCommunitiesGrouped(string id, string accessLevel)
        {
            if (String.IsNullOrEmpty(id) || id == "[]") return Json(new { });
            var parts = id.Trim('[', ']').Split(',');
            //check empty array
            if (parts.Length != 0)
            {
                var intArray = parts.Select(int.Parse).ToList();

                var data = await _context.Communities.OrderBy(i => i.Name).Where(i => intArray.Contains((int)i.DistrictId))
                    .Include(x => x.District)
                    .Select(x => new
                    {
                        id = x.Id,
                        name = x.Name,
                        group = x.District.Name,
                        population = x.Population,
                        totalPopulation = _context.Communities
                            .Where(c => c.DistrictId == x.DistrictId)
                            .Sum(c => c.Population)
                    }).ToListAsync();
                return Json(data);
            }
            else
            {
                return Json("");
            }
        }

        [HttpGet]
        [Route("data/GetCommunities/{id}/{accessLeve?}")]
        public async Task<JsonResult> GetCommunities(int id, string accessLevel)
        {
            var data = await _context.Communities.OrderBy(i => i.Name).Where(i => i.DistrictId == id).Select(x => new
            {
                id = x.Id,
                name = x.Name
            }).ToListAsync();
            return Json(data);
        }


        [HttpGet]
        [Route("data/GetPartnerEnumerators/{id}/{accessLeve?}")]
        public async Task<JsonResult> GetPartnerEnumerators(int id, string accessLevel)
        {
            var data = await _context.Enumerators.OrderBy(i => i.CreatedOn).Where(i => i.PartnerId == id).Select(x => new
            {
                id = x.Id,
                name = x.FullName
            }).ToListAsync();
            return Json(data);
        }


        [HttpGet]
        [Route("data/GetClusterHouseholds/{id}")]
        public async Task<JsonResult> GetClusterHouseholds(int id)
        {
            var data = await _context.Clusters.OrderBy(i => i.CreatedOn).Where(i => i.Id == id).Select(x => new
            {
                id = x.Id,
                name = x.ClusterName,
                clusterhouseholdpolution = _context.ClusterCommunities
                    .Where(cc => cc.ClusterId == x.Id)
                    .Select(i => (int)i.Community.Population)
                    .Sum()
            }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetCommunitiesHouseholds/{id}")]
        public async Task<JsonResult> GetCommunitiesHouseholds(int id)
        {
            var data = await _context.ClusterCommunities
            .Where(cc => cc.Id == id) // Filter by ClusterCommunity ID
            .Join(_context.Communities,
                clusterCommunity => clusterCommunity.CommunityId, // Join on CommunityId from ClusterCommunities
                community => community.Id,                       // With Id from Communities
                (clusterCommunity, community) => new             // Project result
                {
                    id = clusterCommunity.Id,
                    communitypopulation = community.Population   // Get Population from Communities table
                })
            .FirstOrDefaultAsync();
            return Json(data);
        }


        [HttpGet]
        [Route("data/GetCommunitiesHouseholdsCluster/{id}")]
        public async Task<JsonResult> GetCommunitiesHouseholdsCluster(int id)
        {
            var data = await _context.Communities.OrderBy(i => i.CreatedOn).Where(i => i.Id == id).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                communitypopulation = x.Population
            }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetPartnerDevices/{id}/{accessLeve?}")]
        public async Task<JsonResult> GetPartnerDevices(int id, string accessLevel)
        {
            var enumerator = await _context.Enumerators.Where(x => x.Id == id).FirstOrDefaultAsync();
            var data = await _context.UnAssignedDevicesView.Select(x => new
            {
                id = x.Id,
                name = x.DisplayName
            }).ToListAsync();
            return Json(data);
        }



        [HttpGet]
        public async Task<JsonResult> GetCommunityCentres(int id)
        {
            var data = await _context.RegistrationCentres
                .OrderBy(i => i.Name)
                .Where(i => i.CommunityId == id).Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();
            return Json(data);
        }


        [HttpGet]
        public async Task<JsonResult> GetPlanCentres(int id)
        {
            var data = await _context.RegistrationPeriodCentres
                .Include(x=>x.Centre)
                .OrderBy(i => i.Centre.Name)
                .Where(i => i.PeriodId == id).Select(x => new
                {
                    id = x.CentreId,
                    name = x.Centre.Name
                }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetRegistrationPlans(int id) // id: PartnerId
        {
            var data = await _context.RegistrationPlans
                .OrderBy(i => i.Name)
                .Where(i => i.RegistrationPlanStates.Any(rps => rps.PartnerId == id || rps.QAPartnerId == id))
                .Where(i => i.Status.Code == "Open")
                .Select(x => new { id = x.Id, name = x.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetRegistrationPlansByPartners(string id) // id: PartnerId
        {
            if (String.IsNullOrEmpty(id) || id == "[]") return Json("");
            var partners = id.Trim('[', ']').Split(',').Select(int.Parse).ToList();
            if (partners.Count == 0) return Json("");
            var data = await _context.RegistrationPlans
                .OrderBy(i => i.Name)
                .Where(i => i.RegistrationPlanStates.Any(rps => partners.Contains((int)rps.PartnerId) || partners.Contains((int)rps.QAPartnerId)))
                .Where(i => i.Status.Code == "Open")
                .Select(x => new { id = x.Id, name = x.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetPlanStates(int id) // id: RegistrationPlanId
        {
            var data = await _context.RegistrationPlanStates
                .Include(i => i.State)
                .OrderByDescending(i => i.Id)
                .Where(i => i.RegistrationPlanId == id)
                .Select(x => new { id = x.Id, name = x.State.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetStatesFromPlan(int id) // id: RegistrationPlanIds
        {
            var data = await _context.RegistrationPlanStates
                .Include(i => i.State)
                .OrderByDescending(i => i.Id)
                .Where(i => i.RegistrationPlanId == id)
                .Select(x => new { id = x.State.Id, name = x.State.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetMultipleDistrictsFromPlanAndStates/{planId}/{stateIds}")]
        public async Task<JsonResult> GetMultipleDistrictsFromPlanAndStates(int planId, string stateIds) // id: RegistrationPlanIds
        {
            if (!ValidateStrings([stateIds])) return Json("");
            var states = stateIds.Trim('[', ']').Split(',').Select(int.Parse).ToList();
            //check empty array
            if (states.Count == 0)
                return Json("");
            var data = await _context.RegistrationPlanDistricts
                .Include(i => i.District)
                .OrderByDescending(i => i.Id)
                .Where(i => i.RegistrationPlanState.RegistrationPlanId == planId && states.Contains((int)i.RegistrationPlanStateId))
                .Select(x => new { id = x.District.Id, name = x.District.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetPlanDistricts(int id) // id: RegistrationPlanStateId
        {
            var data = await _context.RegistrationPlanDistricts
                .Include(i => i.District)
                .OrderByDescending(i => i.Id)
                .Where(i => i.RegistrationPlanStateId == id)
                .Select(x => new { id = x.Id, name = x.District.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetEnumerationAreas(int id) // id: RegistrationPlanDistrictId
        {
            var data = await _context.EnumerationAreas
                .Where(i => i.RegistrationPlanDistrictId == id)
                .OrderByDescending(i => i.Id)
                .Select(x => new { id = x.Id, name = x.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetEnumerationAreasFromDistricts(string id) // id: RegistrationPlanDistrictId
        {
            if (!ValidateStrings([id])) return Json("");
            var districts = id.Trim('[', ']').Split(',').Select(int.Parse).ToList();
            if (districts.Count == 0)  return Json("");
            var data = await _context.EnumerationAreas
                .Where(i => districts.Contains(i.RegistrationPlanDistrict.DistrictId))
                .OrderByDescending(i => i.Id)
                .Select(x => new { id = x.Id, name = x.Name }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Route("data/GetEnumeratorsWithoutDevices/{id}/{userTypeId}")]
        public async Task<JsonResult> GetEnumeratorsWithoutDevices(int id, int userTypeId) // id: EnumerationAreaId
        {
            var data = await _context.Enumerators // Are part of a team which is assigned to an EA
                .Where(i => i.TeamMembership.Any(tm => tm.Team.EnumerationTeamAreas.Any(eta => eta.EnumerationAreaId == id && eta.Status.Code == "Assigned")))
                .Where(i => !i.EnumeratorDevices.Any(i => i.Status.Code == "Assigned"))
                .Where(i => i.UserTypeId == userTypeId)
                .OrderByDescending(i => i.Id)
                .Select(x => new { id = x.Id, name = x.FullName }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetSupervisors(int id)
        {
            var data = await _context.Enumerators.OrderBy(i => i.FirstName)
                .Where(i => i.Role.Name == "Supervisor" && i.RegistrationCentreId == id  && i.IsApproved && i.IsActive).Select(x => new
            {
                id = x.Id,
                name = x.FullName
            }).ToListAsync();
            return Json(data);
        }
        [HttpGet]
        public async Task<JsonResult> GetThirdPartySupervisors(int id)
        {
            var userId = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();
            var data = await _context.Enumerators.OrderBy(i => i.FirstName)
            .Where(i => i.Role.Name == "Third Party Supervisors" && i.RegistrationCentreId == id && i.PartnerId == partner.PartnerId)
            .Select(x => new
            {
                id = x.Id,
                name = x.FullName
            }).ToListAsync();
            return Json(data);
        }
        [HttpGet]
        public async Task<JsonResult> GetEnumerators(int id)
        {
            var data = await _context.Enumerators.OrderBy(i => i.FirstName)
                .Where(i => i.SupervisorId == id).Select(x => new
                {
                    id = x.Id,
                    name = x.FullName
                }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetEnumeratorsFromEAs(string id)
        {
            if (!ValidateStrings([id])) return Json("");
            var eas = id.Trim('[', ']').Split(',').Select(int.Parse).ToList();
            if (eas.Count == 0) return Json("");
            var data = await _context.Enumerators // Are part of a team which is assigned to an EA
                .Where(i => i.TeamMembership.Any(tm => tm.Team.EnumerationTeamAreas.Any(eta => eas.Contains(eta.EnumerationAreaId))))
                .Where(i => !i.EnumeratorDevices.Any(i => i.Status.Code == "Assigned"))
                .Where(i => i.Role.Code == "Enumerator")
                .OrderByDescending(i => i.Id)
                .Select(x => new { id = x.Id, name = x.FullName }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetSupervisorsFromEAs(string id)
        {
            if (!ValidateStrings([id])) return Json("");
            var eas = id.Trim('[', ']').Split(',').Select(int.Parse).ToList();
            if (eas.Count == 0) return Json("");
            var data = await _context.Enumerators // Are part of a team which is assigned to an EA
                .Where(i => i.TeamMembership.Any(tm => tm.Team.EnumerationTeamAreas.Any(eta => eas.Contains(eta.EnumerationAreaId))))
                .Where(i => !i.EnumeratorDevices.Any(i => i.Status.Code == "Assigned"))
                .Where(i => i.Role.Code == "Enumerator")
                .OrderByDescending(i => i.Id)
                .Select(x => new { id = x.Id, name = x.FullName }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetThirdPartyEnumerators(int id)
        {
            var userId = User.GetUserId();
            var partner = await _context.PartnerUsers.Where(x => x.UserId == userId).FirstOrDefaultAsync();
            var data = await _context.Enumerators.OrderBy(i => i.FirstName)
                .Where(i => i.SupervisorId == id && i.PartnerId == partner.PartnerId).Select(x => new
                {
                    id = x.Id,
                    name = x.FullName
                }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        public async Task<JsonResult> GetAvailableSampleSize(int stateId, int? regionId, int? districtId, int? planId)
        {
            Expression<Func<Household, bool>> filter = i => i.TypeId == 1 && i.Status.Code == "USRH" && i.District.Region.StateId == stateId;
            if (regionId != null)
                filter = filter.And(i => i.District.RegionId == regionId);
            if (districtId != null)
                filter = filter.And(i => i.DistrictId == districtId);
            if (planId != null)
                filter = filter.And(i => i.RegistrationPlanId == planId);
            return Json(await _context.Households.Where(filter).CountAsync());
        }
        [HttpGet]
        public async Task<JsonResult> GetPersonDetails(int id)
        {
            try
            {
                var results = await _context.HouseholdMembers.SingleOrDefaultAsync(x => x.Id == id);

                return Json(results);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                return Json("");
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetHouseHeadDetails(int id)
        {
            try
            {
                var results = await _context.HouseholdMembers.SingleOrDefaultAsync(x => x.Relationship.Code == "Self" && x.HouseholdId == id);
                return Json(results);
            }
            catch (Exception e)
            {
                ElmahExtensions.RaiseError(e);
                return Json("");
            }
        }
        [HttpGet]
        [Route("data/GetAccessLevel/{id}")]
        public async Task<JsonResult> GetAccessLevel(string id)
        {
            var data = await _context.Roles.Include(i => i.AccessLevel)
                .FirstOrDefaultAsync(i => i.Code == id);
            return Json(data.AccessLevel.Description.ToLower());
        }

        [HttpGet]
        [Route("data/GetTeamsByPartner/{id}")]
        public async Task<JsonResult> GetTeamMembers(int id)
        {
            var excludedEnumeratorIds = await _context.EnumerationTeamMembers
            .Where(m => m.StatusId == 3394)
            .Select(m => m.EnumeratorId)
            .ToListAsync();

            // Step 2: Get available enumerators excluding the ones with StatusId = 3394
            var availableEnumerators = await _context.EnumerationTeamUsersView
                .Where(i => i.PartnerId == id &&
                //i.RoleName != "Outreach Officer" &&
                            (!_context.EnumerationTeamMembers
                                .Select(m => m.EnumeratorId).Contains(i.Id) ||
                                _context.EnumerationTeamMembers
                                .Any(m => m.EnumeratorId == i.Id && m.Status.Code == "Active")) &&
                            !excludedEnumeratorIds.Contains(i.Id)
                            )
                .Select(e => new
                {
                    Id = e.Id,
                    FullName = e.FirstName + " " + e.MiddleName + " " + e.LastName, // Adjust as necessary
                    RoleName = e.RoleName,
                    UserName = e.Username,
                    Email = e.Email,
                    IsActive = e.IsActive,
                    ExpiryDate = e.ExpiryDate
                })
                .ToListAsync();

            return Json(new { success = true, enumerators = availableEnumerators });
        }

        [HttpGet]
        [Route("data/GetTeamsByPartnerSearch/{id}")]
        public async Task<JsonResult> GetTeamMembers(int id, string roleId = null, string name = null, string phoneNumber = null, string username = null, string email = null)
        {

            int PassParterId = (int)HttpContext.Session.GetInt32("MembersParterId");
            // Excluded enumerator IDs
            var excludedEnumeratorIds = await _context.EnumerationTeamMembers
                .Include(m => m.Status)
                .Where(m => m.Status.Code == "Active")
                .Select(m => m.EnumeratorId)
                .ToListAsync();

            // Query for available enumerators
            var query = _context.EnumerationTeamUsersView
                .Where(i => i.PartnerId == PassParterId &&
                            (!_context.EnumerationTeamMembers.Select(m => m.EnumeratorId).Contains(i.Id) ||
                             _context.EnumerationTeamMembers.Any(m => m.EnumeratorId == i.Id && m.Status.Code == "Removed")) &&
                            !excludedEnumeratorIds.Contains(i.Id));

            // Apply filtering based on optional parameters
            if (!string.IsNullOrEmpty(roleId))
            {
                query = query.Where(i => i.RoleId == roleId);
            }
            if (!string.IsNullOrEmpty(name))
            {
                var trimmedName = name.Trim();
                query = query.Where(i => (i.FirstName + " " + i.MiddleName + " " + i.LastName).Contains(trimmedName));
            }

            if (!string.IsNullOrEmpty(phoneNumber))
            {
                var trimmedPhoneNumber = phoneNumber.Trim();
                query = query.Where(i => i.PhoneNumber.Contains(trimmedPhoneNumber));
            }

            if (!string.IsNullOrEmpty(username))
            {
                var trimmedUsername = username.Trim();
                query = query.Where(i => i.Username.Contains(trimmedUsername));
            }

            if (!string.IsNullOrEmpty(email))
            {
                var trimmedEmail = email.Trim();
                query = query.Where(i => i.Email.Contains(trimmedEmail));
            }

            var availableEnumerators = await query.Select(e => new
            {
                Id = e.Id,
                FullName = e.FirstName + " " + e.MiddleName + " " + e.LastName,
                RoleName = e.RoleName,
                UserName = e.Username,
                Email = e.Email,
                IsActive = e.IsActive,
                ExpiryDate = e.ExpiryDate
            }).ToListAsync();

            return Json(new { success = true, enumerators = availableEnumerators });
        }


        [HttpPost]
        [Route("data/UpdateTeamSession/{id}/{roleid}/{isChecked}")]
        public async Task<JsonResult> UpdateTeamSession(string id, string roleid, bool isChecked)
        {
            // Retrieve the selected team members from the session
            var selectedIds = HttpContext.Session.GetString("SelectedTeamMembers");

            // Initialize the list if the session string is null or empty
            var selectedList = string.IsNullOrEmpty(selectedIds)
                ? new List<TeamMemberSelection>()
                : JsonConvert.DeserializeObject<List<TeamMemberSelection>>(selectedIds);

            if (isChecked)
            {
                // Check if the id and roleId combination is already present
                if (!selectedList.Any(item => item.Id == id && item.RoleId == roleid))
                {
                    selectedList.Add(new TeamMemberSelection { Id = id, RoleId = roleid });
                }
            }
            else
            {
                // Remove the item if unchecked
                selectedList.RemoveAll(item => item.Id == id && item.RoleId == roleid);
            }

            // Update the session with the modified list
            HttpContext.Session.SetString("SelectedTeamMembers", JsonConvert.SerializeObject(selectedList));

            return Json(new { success = true, selectedMembers = selectedList });
        }

        // Class to hold selected member information
        public class TeamMemberSelection
        {
            public string Id { get; set; }
            public string RoleId { get; set; }
        }


    }
}