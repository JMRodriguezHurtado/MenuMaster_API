namespace GSUPAXRADARMainMenu.Core.Entities
{
    public class SettingsAuthenticate
    {
        public string? OriginCors { get; set; }
        public string? Secret { get; set; }
        public string? Issuer { get; set; }
        public string? Audience { get; set; }
        public int Duration { get; set; }
    }
}