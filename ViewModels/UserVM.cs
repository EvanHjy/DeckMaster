using System.ComponentModel.DataAnnotations;

namespace DeckMaster.ViewModels
{
    public class UserVM
    {
        public int Id { get; set; }
        [Display(Name =("First Name"))]
        //public string FirtName { get; set; } = string.Empty;
        //[Display(Name =("Last Name"))]
        //public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
