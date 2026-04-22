using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.Model
{
    internal class ZipCodeCity
    {
        public ZipCodeCity(int zipCodeCityId, string zipCode, string city)
        {
            ZipCodeCityId = zipCodeCityId;
            ZipCode = zipCode;
            City = city;
        }

        public int ZipCodeCityId { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
    }
}
