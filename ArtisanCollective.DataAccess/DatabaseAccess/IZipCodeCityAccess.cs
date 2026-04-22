using ArtisanCollective.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface IZipCodeCityAccess
    {
        IEnumerable<ZipCodeCity>? GetZipCodeCities();
        ZipCodeCity? GetZipCodeCityById(int targetId);

        int CreateZipCodeCity(ZipCodeCity zipCodeCityToAdd);
        bool UpdateZipCodeCity(ZipCodeCity zipCodeCityToUpdate);
        bool DeleteZipCodeCity(int targetId);
    }
}
