using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Business.Model
{
    public class SystemSettingCategory
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }

    public class SystemSetting
    {
        public long Id { get; set; }
        public string Key { get; set; }
        public string Val { get; set; }
        public int SystemSettingCategoryId { get; set; }
        public SystemSettingCategory SystemSettingCategory { get; set; }
    }


    public class Person
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNumber { get; set; }
        public string Vatnumber { get; set; }
        public string Mobile { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string TownCity { get; set; }
        public string Region { get; set; }
        public string Postcode { get; set; }
        public string Country { get; set; }
        public string Notes { get; set; }
    }

    public class Supplier : Person
    {
        public long Id { get; set; }

    }
    public class Customer : Person
    {
        public long Id { get; set; }
    }
    public class Vehicle
    {
        public long Id { get; set; }
        public string Owner { get; set; }
        public string Registration { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Make { get; set; }
        public string Derivative { get; set; }
        public string VIN { get; set; }
        public string RegDate { get; set; }
        public string Dateofmanufacture { get; set; }
        public string Odometerreading { get; set; }
        public string Color { get; set; }
        public string Paintcode { get; set; }
        public string Trim { get; set; }
        public string Fuel { get; set; }
        public string Doorplan { get; set; }
        public string Gearbox { get; set; }
        public string Gearboxno { get; set; }
        public string Enginecode { get; set; }
        public string Enginesize { get; set; }
        public string Power { get; set; }
        public string Keyno { get; set; }
        public string Radiono { get; set; }
        public string Notes { get; set; }

    }
    public class Job
    {
        public long Id { get; set; }
        public int VehicleId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }

        public string UserId { get; set; }
        public string AdvisorId { get; set; }
        public string Notes { get; set; }

        public string Bay { get; set; }

        public string KilometersIn { get; set; }
        public string KilometersOut { get; set; }

    }

    public class Labour
    {
        public long Id { get; set; }
    }
    public class Repair
    {
        public long Id { get; set; }

    }



    public class TaxRate
    {
        public long Id { get; set; }
    }

    public class UserCode
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class UserCodeDetail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }

    }

    public class Workshop
    {
        public int Id { get; set; }
        public string Logo { get; set; }
        public string WorkshopName { get; set; }
        public string VATNumber { get; set; }
        public string Country { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string TownCity { get; set; }
        public string Region { get; set; }
        public string PostCode { get; set; }
        public string Telephone { get; set; }
        public string Fax { get; set; }
        public string Currency { get; set; }
        public string SystemDateFormats { get; set; }

    }

    public class PaymentMethod
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }

    }

    public class Bay
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
    }

    public class RepairType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
    }

    public class Product
    {

        public int Id { get; set; }
        public string SKU { get; set; }
        public int StockKeepingUnit { get; set; }
        public int ItemName { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public int StatusId { get; set; }

    }
}
