using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace ShipmentModel
{
    public class Login
    {
        [Required(ErrorMessage = "Please Field a Username")]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Please Field a Password")]
        public string Password { get; set; }
    }
}
