namespace GSUPAXRADARMainMenu.Core.Entities
{
    public class SecurityKeys
    {
        public string? AESKey { get; set; }
        public string? AESHmac { get; set; }
        public string? ECCKey { get; set; }
        public string? ECCIv { get; set; }
    }
}