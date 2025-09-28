using System.ComponentModel.DataAnnotations;

namespace Desafio_técnico_Back_End_Pleno_API.Enum
{
    public enum TipoPlanoEnum
    {
        [Display(Name = "Mensal")]
        Mensal = 1,

        [Display(Name = "Trimestral")]
        Trimestral = 2,

        [Display(Name = "Anual")]
        Anual = 3
    }
}
