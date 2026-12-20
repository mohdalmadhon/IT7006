namespace App.Forms.Common
{
    /// <summary>
    /// Implemented by pages that change the dashboard heading, for example when showing one student's details.
    /// </summary>
    public interface IPageHeading
    {
        string Heading { get; }
        string Subtitle { get; }
    }
}
