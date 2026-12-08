using System;
using System.Collections.Generic;
using System.Text;

namespace SailClubClassLibrary.Exceptions
{
    public class DuplicateMemberException : Exception
    {
        public DuplicateMemberException(string? message) : base(message) { }
    }
}
