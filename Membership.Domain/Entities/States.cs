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
    public class States : BaseEntity
    {
        [Key]
        [Column("StateId")]
        public int Id { get; set; }
        public string StateName { get; set; }
        public int CountryId { get; set; }
    }
}
