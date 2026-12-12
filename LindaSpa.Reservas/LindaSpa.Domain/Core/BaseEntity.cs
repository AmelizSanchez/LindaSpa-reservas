namespace LindaSpa.Domain.Core;

public abstract class BaseEntity
{
	public int Id { get; set; }

	public abstract string ObtenerResumen();
}