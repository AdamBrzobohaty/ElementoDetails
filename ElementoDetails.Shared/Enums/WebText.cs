
namespace ElementoDetails.Shared.Enums
{
    using System.ComponentModel.DataAnnotations;

    public enum WebText
    {
        [Display(Name = "Hlavní Stránka nadpis")] MainPageHeader,
        [Display(Name = "Hlavní Stránka ř1")] MainPageLine1,
        [Display(Name = "Hlavní Stránka ř2")] MainPageLine2,
        [Display(Name = "Hlavní Stránka ř3")] MainPageLine3,
        [Display(Name = "Hlavní Stránka ř4")] MainPageLine4
    }
}
