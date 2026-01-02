using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using USR.Business.Models;

namespace USR.ViewModels.MobileApp
{
	public class HouseholdMonthsAwayViewModel
	{
        public int HouseholdId { get; set; }

        public int MonthId { get; set; }
    }
}

