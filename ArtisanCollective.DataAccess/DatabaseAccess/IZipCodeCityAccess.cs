using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DataAccess.DatabaseAccess
{
    internal interface IZipCodeCityAccess
    {
        IEnumerable<ZipCodeCityAccess>? GetZipCodeCities();
        ZipCodeCityAccess? GetZipCodeCityById(int targetId);

        int CreateZipCodeCity(ZipCodeCityAccess zipCodeCityToAdd);
        bool UpdateZipCodeCity(IZipCodeCityAccess zipCodeCityToUpdate);
        bool DeleteZipCodeCity(int targetId);
    }
}
