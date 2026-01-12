namespace GSUPAXRADARMainMenu.Core.Entities
{
    /// <summary>
    /// MainMenu Entity Class
    /// </summary>
    public class MainMenu
    {
        /// <summary>
        /// MenuId Property
        /// </summary>
        public int MenuId { get; set; }

        /// <summary>
        /// Menu Property
        /// </summary>
        public string Menu { get; set; }

        /// <summary>
        /// ParentMenuId Property
        /// </summary>
        public int ParentMenuId { get; set; }

        /// <summary>
        /// Url Property
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Orden Property
        /// </summary>
        public int Orden { get; set; }

        /// <summary>
        /// Parent Property
        /// </summary>
        public string Parent { get; set; }

        /// <summary>
        /// UrlV2 Property
        /// </summary>
        public string UrlV2 { get; set; }

        /// <summary>
        /// Migrated Property
        /// </summary>
        public bool Migrated { get; set; }

        /// <summary>
        /// Role Property
        /// </summary>
        public string UserRole { get; set; }

    }
}