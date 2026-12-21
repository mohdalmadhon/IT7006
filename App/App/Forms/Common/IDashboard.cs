using System;

namespace App.Forms.Common
{
    // Implemented by every dashboard so the application can listen for logout and rebuild requests
    public interface IDashboard
    {
        event EventHandler LogoutRequested;
    }
}
