namespace Sysend.Blazor;

public class SysendConnectedEventArgs : EventArgs
{
    public string UID { get; set; }
    public bool IsPrimary { get; set; }
}