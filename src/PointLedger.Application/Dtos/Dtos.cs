using System;
using System.Collections.Generic;
using System.Text;

namespace PointLedger.Application.Dtos
{
    public record CreateMemberRequest(string Username, string FirstName, string LastName, string Email, string ContactNumber);
    public record MemberDto(int UserId, int WalletId, string Username, long Balance);
    public record WalletDto(int Id, int UserId, long Balance);
}
