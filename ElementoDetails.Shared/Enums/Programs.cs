using System.ComponentModel.DataAnnotations;

namespace ElementoDetails.Shared.Enums
{
    public enum Programs
    {
        [Display(Name = "Balíček : Příprava na zimu (kůže) 3800kč")] PripravaNaZimuKuze,
        [Display(Name = "Balíček : Příprava na zimu (látka) 4300kč")] PripravaNaZimuLatka,
        [Display(Name = "Perfect shine ")] PerfectShine,
        [Display(Name = "Ultimate clean")] UltimateClean,
        [Display(Name = "Diamond clean")] DiamondClean,
        [Display(Name = "Pokročilý syntetický vosk")] PokrocilySyntetickyVosk,
        [Display(Name = "Odolná Keramická Ochrana Laku")] OdolnaKeramickaOchranaLaku,
        [Display(Name = "Keramický povlak pro kožené čalounění")] KeramickyPovlakProKozeneCalouneni,
        [Display(Name = "Inovovaná keramická ochrana na plasty")] KeramickaOchranaNaPlasty,
        [Display(Name = "Tekuté stěrače")] TekuteSterace,
        [Display(Name = "Dekontaminace laku")] DekontaminaceLaku,
        [Display(Name = "Strojní leštění laku")] StrojniLesteniLaku,
        [Display(Name = "Renovace laku")] RenovaceLaku,
        [Display(Name = "Desinfekce ozonem")] DesinfekceOzonem,
        [Display(Name = "Leštění klavírního laku v interiéru")] LesteniKlavinihoLaku,
        [Display(Name = "Renovace světěl")] RenovaceSvetel,
    };
}
