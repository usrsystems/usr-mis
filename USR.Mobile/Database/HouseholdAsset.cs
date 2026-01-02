using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace USR.Mobile.Database
{
    public class HouseholdAsset
    {

        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public int HouseholdId { get; set; }

        [Ignore]
        public Registration Household { get; set; }
        public int AssetId { get; set; }

        [Ignore]
        public SystemCodeDetail Asset { get; set; }
        public int AssetTypeId { get; set; }

        [Ignore]
        public SystemCode AssetType { get; set; }

        public int AssetNumber { get; set; }

        public string GpsLongitude { get; set; }

        public string GpsLatitude { get; set; }

        public string GpsAltitude { get; set; }

        public string AssetPhoto { get; set; }
        public byte[] AssetPhotoBytes { get; set; }
    }

}
