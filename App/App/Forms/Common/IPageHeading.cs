namespace App.Forms.Common
{
    // Implemented by pages that change the dashboard heading, for example when showing one student's details
    public interface IPageHeading
    {
        string Heading { get; }
        string Subtitle { get; }
    }
}
