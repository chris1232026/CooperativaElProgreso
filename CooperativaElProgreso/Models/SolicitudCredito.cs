using System.ComponentModel.DataAnnotations;

namespace CooperativaElProgreso.Models
{
    public class SolicitudCredito : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del socio es obligatorio.")]
        [StringLength(60, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 60 caracteres.")]
        [Display(Name = "Socio *")]
        public string Socio { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula de identidad es obligatoria.")]
        [RegularExpression(@"^\d{5,8}$", ErrorMessage = "Solo dígitos, entre 5 y 8 números (ej: 7845123).")]
        [Display(Name = "Cédula de identidad *")]
        public string CedulaIdentidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ingreso mensual es obligatorio.")]
        [Range(0.01, 9999999.99, ErrorMessage = "Debe ser un número mayor que cero.")]
        [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Máximo dos decimales (ej: 3500.50).")]
        [Display(Name = "Ingreso mensual (Bs) *")]
        public decimal IngresoMensual { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de crédito.")]
        [Display(Name = "Tipo de crédito *")]
        public string TipoCredito { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto solicitado es obligatorio.")]
        [Range(500, 50000, ErrorMessage = "El monto debe estar entre Bs 500 y Bs 50 000.")]
        [Display(Name = "Monto solicitado (Bs) *")]
        public decimal MontoSolicitado { get; set; }

        [Required(ErrorMessage = "El plazo es obligatorio.")]
        [Range(6, 36, ErrorMessage = "El plazo debe ser un número entero entre 6 y 36 meses.")]
        [Display(Name = "Plazo (meses) *")]
        public int PlazoMeses { get; set; }

        [Display(Name = "Garante")]
        public string? Garante { get; set; }

        [Display(Name = "Acepto las condiciones *")]
        public bool AceptaCondiciones { get; set; }

        // Propiedad calculada: Cuota estimada
        public decimal CuotaEstimada => PlazoMeses > 0 ? Math.Round(MontoSolicitado / PlazoMeses, 2) : 0;

        // Validaciones condicionales y cruzadas (Servidor)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Regla 1: No superar 10 veces el ingreso mensual
            if (IngresoMensual > 0 && MontoSolicitado > (IngresoMensual * 10))
            {
                yield return new ValidationResult(
                    $"El monto no puede superar 10 veces su ingreso mensual (máximo Bs {(IngresoMensual * 10):N2}).",
                    new[] { nameof(MontoSolicitado) });
            }

            // Regla 2: Garante obligatorio solo si el monto supera Bs 20 000
            if (MontoSolicitado > 20000 && string.IsNullOrWhiteSpace(Garante))
            {
                yield return new ValidationResult(
                    "El garante es obligatorio cuando el monto supera Bs 20 000.",
                    new[] { nameof(Garante) });
            }

            // Regla 3: Aceptar condiciones obligatorio
            if (!AceptaCondiciones)
            {
                yield return new ValidationResult(
                    "Debe aceptar las condiciones para guardar.",
                    new[] { nameof(AceptaCondiciones) });
            }
        }
    }
}
