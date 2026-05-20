using ArtisanCollective.DesktopClient.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArtisanCollective.DesktopClient.ServiceAccess
{
    internal interface IOrderLineAccess
    {
        Task<IEnumerable<OrderLine>?> GetOrderLinesAsync(int id = -1);
    }
}
