namespace GSUPAXRADARMainMenu.Application.DTO
{
    /// <summary>
    /// SubMenuDto Data Transfer Object Class
    /// </summary>
    public class SubMenuDto
    {
        /// <summary>
        /// Name Property
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// SubMenu Property
        /// </summary>
        public List<SubMenuLevelOneDto> SubMenu { get; set; }

        /// <summary>
        /// Migrated Property
        /// </summary>
        public bool Migrated { get; set; }

        /// <summary>
        /// Path Property
        /// </summary>
        public string Path { get; set; }

    }
}