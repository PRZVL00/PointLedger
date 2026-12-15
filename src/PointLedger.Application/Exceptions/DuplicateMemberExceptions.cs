using System;
using System.Collections.Generic;
using System.Text;

namespace PointLedger.Application.Exceptions
{
    public class DuplicateMemberException(string field, string value) : Exception($"A member with the same {field} '{value}' already exists.");
    
}
