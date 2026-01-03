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
    public class Districts : BaseEntity
    {
        [Key]
        [Column("DistrictId")]
        public int Id { get; set; }
        public string DistrictName { get; set; }

        [Column("StateId")]
        public int StateId { get; set; }
    }
}
