using System;
using Microsoft.EntityFrameworkCore;
using USR.Business.Models;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdAssetViewModel
	{
        public int HouseholdId { get; set; }

        public int AssetId { get; set; }

        public int AssetTypeId { get; set; }

        public int AssetNumber { get; set; }
    }
}

