using Membership.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Entities
{
    public class MemberCategoryMaster : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; }
        //public ICollection<MemberCategoryMaster>  memberCategoryMasters { get; set; }
    }
}
