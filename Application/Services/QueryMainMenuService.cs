using AutoMapper;
using GSUPAXRADARMainMenu.Application.DTO;
using GSUPAXRADARMainMenu.Core.Entities;
using GSUPAXRADARMainMenu.Core.Interfaces;

namespace GSUPAXRADARMainMenu.Application.Services
{
    /// <summary>
    /// QueryMainMenuService Class
    /// </summary>
    public class QueryMainMenuService
    {
        #region Repository
        private readonly IQueryMainMenuRepository _queryMainMenuRepository;
        private readonly DecryptService _decryptService;
        private readonly IMapper _mapper;
        private readonly ILogger<QueryMainMenuService> _logger;

        /// <summary>
        /// QueryPaymentProcessService Constructor
        /// </summary>
        /// <param name="queryMainMenuRepository"></param>
        /// <param name="decryptService"></param>
        /// <param name="mapper"></param>
        /// <param name="logger"></param>
        public QueryMainMenuService(IQueryMainMenuRepository queryMainMenuRepository, DecryptService decryptService, IMapper mapper, 
            ILogger<QueryMainMenuService> logger)
        {
            _queryMainMenuRepository = queryMainMenuRepository;
            _decryptService = decryptService;
            _mapper = mapper;
            _logger = logger;
        }
        #endregion

        /// <summary>
        /// Método que envia la petición de consulta de negocios a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<BusinessDto>> GetBusiness()
        {
            var businesses = await _queryMainMenuRepository.GetBusiness();
            return _mapper.Map<IEnumerable<BusinessDto>>(businesses);
        }

        /// <summary>
        /// Método que envia la petición de consulta de menu principalpor usuario a la capa de infraestructura y devuelve la respuesta al controlador
        /// </summary>
        /// <param name="applicationUser"></param>
        /// <returns></returns>
        public async Task<IEnumerable<MainMenuDto>> GetMainMenu(string applicationUser)
        {
            List<MainMenu> lstParents = new List<MainMenu>();
            List<MainMenu> lstChildren = new List<MainMenu>();
            List<MainMenu> lstSubChildren = new List<MainMenu>();
            List<MainMenu> lstSubChildrenLevelOne = new List<MainMenu>();
            List<MainMenuDto> mainMenuDto = new List<MainMenuDto>();
            int i = 0, j = 0, k = 0;

            string sApplicationUser = _decryptService.DecryptApplicationUser(applicationUser ?? string.Empty);
            var menu = await _queryMainMenuRepository.GetMainMenu(sApplicationUser);

            lstParents = menu.Where(m => m.ParentMenuId == 0).ToList();
            var userRole = String.Join(",", menu.Select(m => m.UserRole).Distinct().OrderBy(m => m));

            foreach (var objMenu in menu) {
                foreach (var parent in lstParents) {
                    if (objMenu.ParentMenuId == parent.MenuId) {
                        objMenu.Url = objMenu.Migrated == true ? objMenu.UrlV2 : objMenu.Url;
                        lstChildren.Add(objMenu);
                        lstChildren[i].Parent = parent.Menu;
                        i++;
                    }
                }  
            }

            foreach (var objMenu in menu)
            {
                foreach (var child in lstChildren)
                {
                    if (objMenu.ParentMenuId == child.MenuId)
                    {
                        objMenu.Url = objMenu.Migrated == true ? objMenu.UrlV2 : objMenu.Url;
                        lstSubChildren.Add(objMenu);
                        lstSubChildren[j].Parent = child.Menu;
                        j++;
                    }
                }
            }

            foreach (var subChild in lstSubChildren)
            {
                foreach (var objMenu in menu)
                {
                    if (objMenu.ParentMenuId == subChild.MenuId)
                    {
                        objMenu.Url = objMenu.Migrated == true ? objMenu.UrlV2 : objMenu.Url;
                        lstSubChildrenLevelOne.Add(objMenu);
                        lstSubChildrenLevelOne[k].Parent = subChild.Menu;
                        k++;
                    }
                }
            }


            foreach (var parent in lstParents)
            {
                var lstMainMenu = new MainMenuDto { UserRole = userRole, Name = parent.Menu, SubMenu = new List<SubMenuDto>() };

                foreach (var child in lstChildren)
                {
                    var lstSubMenu = new SubMenuDto { Name = child.Menu, SubMenu = new List<SubMenuLevelOneDto> { }, Migrated = child.Migrated, Path = child.Url };
                    if (child.ParentMenuId == parent.MenuId)
                    {
                        lstMainMenu.SubMenu.Add(lstSubMenu);
                    }

                    foreach (var subChild in lstSubChildren)
                    {
                        var lstSubMenuLevelOne = new SubMenuLevelOneDto { Name = subChild.Menu, SubMenu = new List<SubMenuLevelTwoDto> { }, Migrated = subChild.Migrated, Path = subChild.Url };
                        if (subChild.ParentMenuId == child.MenuId)
                        {
                            lstSubMenu.SubMenu.Add(lstSubMenuLevelOne);
                        }

                        foreach (var subChildLevelone in lstSubChildrenLevelOne)
                        {
                            if (subChildLevelone.ParentMenuId == subChild.MenuId)
                            {
                                var lstSubMenuLevelTwo = new SubMenuLevelTwoDto { Name = subChildLevelone.Menu, Migrated = subChildLevelone.Migrated, Path = subChildLevelone.Url };
                                lstSubMenuLevelOne.SubMenu.Add(lstSubMenuLevelTwo);
                            }
                        }
                    }
                }
                mainMenuDto.Add(lstMainMenu);
            }

            return _mapper.Map<IEnumerable<MainMenuDto>>(mainMenuDto);
        }

    }
}