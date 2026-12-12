
namespace LindaSpa.Reservas.Web.Models;

public class ServicioDto
{
	public int Id { get; set; }
	public string Nombre { get; set; } = string.Empty;
	public int DuracionMinutos { get; set; }
	public decimal Precio { get; set; }
}
