using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Membership.Domain.Enums
{
    public enum ApplicationStatusEnum
    {
        Submitted = 1,
        FeePaid,
        StaffVerification,
        ManagerReview,
        SecondarRejected,
        CommitteeReview,
        Approved,
        Rejected,
        MemberIdGeneration
    }
    public enum UserRoleEnum
    {
        Member =1,
        Proposer,
        Secondar,
        DocumentScreener, //Admin
        Committee
    }

    public enum StaffVerficationEnum
    {
        DocumentScrutiny=1,
        EligibilityCheck,
        RequestCorrection,
        Approved,
        Rejected
    }
}
