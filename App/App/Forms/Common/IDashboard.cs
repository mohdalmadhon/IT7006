using System;

namespace App.Forms.Common
{
    /// <summary>
    /// Implemented by every dashboard so the application can listen for logout and rebuild requests.
    /// </summary>
    public interface IDashboard
    {
        event EventHandler LogoutRequested;
    }
}
