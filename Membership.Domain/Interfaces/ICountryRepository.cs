using Membership.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Interfaces
{
    public interface ICountryRepository :  IRepository<Countries>
    {
        //Task<List<Countries>> GetAllCountriesAsync();
        Task<Countries?> GetCountryByIdAsync(int id);
    }
}
