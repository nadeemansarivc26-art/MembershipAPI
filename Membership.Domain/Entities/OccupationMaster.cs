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
    public class OccupationMaster : BaseEntity
    {
        [Key]
        [Column("OccupationId")]
        public int Id { get; set; }
        public string OccupationName { get; set; }
    }
   
}
