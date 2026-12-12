
namespace LindaSpa.Reservas.Web.Models;

public class ReservaDto
{
	public int Id { get; set; }
	public int ClienteId { get; set; }
	public int ServicioId { get; set; }
	public int EspecialistaId { get; set; }
	public DateTime FechaHora { get; set; }
}
