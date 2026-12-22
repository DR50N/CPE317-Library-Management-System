using System;

namespace LibraryManagementSystem.Data
{
    // Only messages written for library staff may be shown directly in a dialog.
    public sealed class LibraryRuleException : InvalidOperationException
    {
        internal LibraryRuleException(string message) : base(message) { }
    }
}
