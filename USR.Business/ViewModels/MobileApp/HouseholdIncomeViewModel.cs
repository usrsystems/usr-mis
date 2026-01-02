using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using USR.Business.Models;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdIncomeViewModel
	{
        public int HouseholdId { get; set; }

        public int IncomeTypeId { get; set; }

        public string IncomeName { get; set; }
    }
}

