using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string groupName { get; set; }
       public int menuid { get; set; }
        public string menuname { get; set; }
        public int levelid { get; set; }
        public int parentid { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string CssIcon { get; set; }
    }
    public class Menu
    {
        public Menu()
        {
            SubMenus = new List<SubMenu>();
        }
        public string Name { get; set; }
        public string CssIcon { get; set; }
        public List<SubMenu> SubMenus { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public int Order { get; set; }
    }
    public class SubMenu
    {
        public SubMenu()
        {
            SubsubMenus = new List<SubsubMenu>();
        }
        public string Name { get; set; }
        public string ControllerName { get; set; }
        public List<SubsubMenu> SubsubMenus { get; set; }
        public string ActionName { get; set; }
        public string CssIcon { get; set; }
        public int Order { get; set; }
    }

    public class SubsubMenu
    {
        public SubsubMenu()
        {
            SubL2Menus = new List<SubL2Menu>();
        }
        public string Name { get; set; }
        public string ControllerName { get; set; }
        public List<SubL2Menu> SubL2Menus { get; set; }
        public string ActionName { get; set; }
        public string CssIcon { get; set; }
        public int Order { get; set; }
    }


    public class SubL2Menu
    {
        public string Name { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string CssIcon { get; set; }
        public int Order { get; set; }
    }
}
