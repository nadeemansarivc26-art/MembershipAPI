using Membership.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Entities
{
    public class Countries : BaseEntity
    {
        [Key]
        [Column("CountryId")]
        public  int Id { get; set; }
        public string CountryName { get; set; }
        //public ICollection<States> States { get; set; }
    }
}
