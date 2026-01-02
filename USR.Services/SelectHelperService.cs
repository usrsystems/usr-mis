using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using USR.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USR.Services;

public interface IDropdownViewModel
{
    int? PartnerId { get; }
    int? RegistrationPlanId { get; }
    int? RegistrationCentreId { get; }
    int? SupervisorId { get; }
    int? EnumeratorId { get; }
}

public interface ISelectHelperService
{
    Task<ViewDataDictionary> setPartners(ViewDataDictionary ViewData, int? partnerId);
    Task<ViewDataDictionary> setServiceProviders(ViewDataDictionary ViewData, int? partnerId);
    Task<ViewDataDictionary> setRegistrationPlans(ViewDataDictionary ViewData, int? partnerId, int? registrationPlanId);
    Task<ViewDataDictionary> setRegistrationCentres(ViewDataDictionary ViewData, int? registrationPlanId, int? registrationCentreId);
    Task<ViewDataDictionary> setSupervisors(ViewDataDictionary ViewData, int? registrationCentreId, int? supervisorId);
    Task<ViewDataDictionary> setEnumerators(ViewDataDictionary ViewData, int? supervisorId, int? enumeratorId);
    Task<ViewDataDictionary> setGeolocations(ViewDataDictionary ViewData, int? stateId, int? regionId, int? districtId, int? communityId);
    Task<ViewDataDictionary> setEnumeratorRoles(ViewDataDictionary ViewData, string roleId);
}

public class SelectHelperService: ISelectHelperService
{
    private ApplicationDbContext _context;
    private ViewDataDictionary _viewData;
    private object _model;

    public SelectHelperService (ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ViewDataDictionary> setPartners (ViewDataDictionary ViewData, int? partnerId)
    {
        ViewData["PartnerId"] = new SelectList(await _context.Partners
            .Include(x => x.PartnerType)
            .Include(x => x.Status)
            .Where(i => i.PartnerType.Code == "DATACOLLECTION" && i.Status.Code == "Approved")
            .ToListAsync(), "Id", "PartnerName", partnerId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setServiceProviders (ViewDataDictionary ViewData, int? partnerId)
    {
        ViewData["PartnerId"] = new SelectList(await _context.Partners
            .Include(x => x.PartnerType)
            .Include(x => x.Status)
            .Where(i => new string[] { "DATACOLLECTION", "QUALITYASSURANCE" }.Contains(i.PartnerType.Code) && i.Status.Code == "Approved")
            .ToListAsync(), "Id", "PartnerName", partnerId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setRegistrationPlans(ViewDataDictionary ViewData, int? partnerId, int? registrationPlanId)
    {
        if (partnerId != null)
            ViewData["RegistrationPlanId"] = new SelectList(await _context.RegistrationPlans
                .Where(i => i.PartnerId == partnerId)
                .Select(i => new { i.Id, i.Name })
                .ToListAsync(), "Id", "Name", registrationPlanId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setRegistrationCentres(ViewDataDictionary ViewData, int? registrationPlanId, int? registrationCentreId)
    {
        if (registrationPlanId != null)
            ViewData["RegistrationCentreId"] = new SelectList(await _context.RegistrationPeriodCentres
                .Include(x => x.Centre)
                .OrderBy(i => i.Centre.Name)
                .Where(i => i.PeriodId == registrationPlanId)
                .Select(x => new { Id = x.CentreId, Name = x.Centre.Name })
                .ToListAsync(), "Id", "Name", registrationCentreId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setSupervisors (ViewDataDictionary ViewData, int? registrationCentreId, int? supervisorId)
    {
        if (registrationCentreId != null)
            ViewData["SupervisorId"] = new SelectList(await _context.Enumerators
                .OrderBy(i => i.FirstName)
                .Where(i => i.Role.Name == "Supervisor" && i.RegistrationCentreId == registrationCentreId && i.IsApproved && i.IsActive)
                .Select(x => new { Id = x.Id, Name = x.FullName })
                .ToListAsync(), "Id", "Name", supervisorId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setEnumerators (ViewDataDictionary ViewData, int? supervisorId, int? enumeratorId)
    {
        if (supervisorId != null)
            ViewData["EnumeratorId"] = new SelectList(await _context.Enumerators
                .OrderBy(i => i.FirstName)
                .Where(i => i.Role.Name == "Enumerator" && i.SupervisorId == supervisorId)
                .Select(x => new { Id = x.Id, Name = x.FullName })
                .ToListAsync(), "Id", "Name", enumeratorId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setGeolocations(ViewDataDictionary ViewData, int? stateId, int? regionId, int? districtId, int? communityId)
    {
        ViewData["StateId"] = new SelectList(await _context.States.Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", stateId);
        if (stateId != null)
            ViewData["RegionId"] = new SelectList(await _context.Regions.Where(i => i.StateId == stateId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", regionId);
        if (regionId != null)
            ViewData["DistrictId"] = new SelectList(await _context.Districts.Where(i => i.RegionId == regionId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", districtId);
        if (communityId != null)
            ViewData["CommunityId"] = new SelectList(await _context.Communities.Where(i => i.DistrictId == districtId).Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", communityId);
        return ViewData;
    }

    public async Task<ViewDataDictionary> setEnumeratorRoles(ViewDataDictionary ViewData, string roleId)
    {
        ViewData["RoleId"] = new SelectList(await _context.Roles.Where(i => i.Name == "Supervisor" || i.Name == "Enumerator").Select(i => new { i.Id, i.Name }).ToListAsync(), "Id", "Name", roleId);
        return ViewData;
    }
}
