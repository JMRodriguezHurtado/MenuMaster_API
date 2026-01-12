namespace GSUPAXRADARMainMenu.Application.DTO
{
    public class SubMenuLevelOneDto
    {
        /// <summary>
        /// Name Property
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// SubMenu Property
        /// </summary>
        public List<SubMenuLevelTwoDto> SubMenu { get; set; }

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