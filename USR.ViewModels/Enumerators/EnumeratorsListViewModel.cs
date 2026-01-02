namespace USR.ViewModels.Enumerators
{
    public class EnumeratorsListViewModel
    {
        [DisplayName("User Group")]
        public string RoleId { get; set; }
        [Display(Name = "Access Type")]
        public int? AccessTypeId { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }
        [DisplayName("Mobile Number"), StringLength(12), MaxLength(12), MinLength(12)]
        public string PhoneNumber { get; set; }
        [DisplayName("Name")]
        public string Name { get; set; }
        [DisplayName("Email")]
        public string Email { get; set; }
        public Enumerator Enumerator { get; set; }
        public IPagedList<EnumerationTeamUsersView> Enumerators { get; set; }
        public int? PageSize { get; set; } = 20;
        public int? Page { get; set; } = 1;

        [Display(Name = "Community ")]
        public int? CommunityId { get; set; }

        [Display(Name = "Partner Name ")]
        public int? PartnerId { get; set; }

        [Display(Name = "Registration Plan")]
        public int? RegistrationPlanId { get; set; }

        [Display(Name = "Registration Centre")]
        public int? RegistrationCentreId { get; set; }

    }
}