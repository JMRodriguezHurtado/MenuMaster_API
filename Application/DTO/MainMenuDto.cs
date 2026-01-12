namespace GSUPAXRADARMainMenu.Application.DTO
{
    /// <summary>
    /// MainMenuDto Data Transfer Object Class
    /// </summary>
    public class MainMenuDto
    {
        /// <summary>
        /// UserRole Property
        /// </summary>
        public string UserRole { get; set; }

        /// <summary>
        /// Name Property
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// SubMenu Property
        /// </summary>
        public List<SubMenuDto> SubMenu { get; set; }

    }
}