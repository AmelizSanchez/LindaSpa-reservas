
using System.Net.Http.Json;

namespace LindaSpa.Reservas.Web.Services;

public class SpaApiClient
{
	private readonly HttpClient _http;

	public SpaApiClient(HttpClient http)
	{
		_http = http;
	}

	public async Task<List<T>> GetAllAsync<T>(string endpoint)
	{
		return await _http.GetFromJsonAsync<List<T>>(
			$"api/{endpoint}") ?? new List<T>();
	}

	public async Task CreateAsync<T>(string endpoint, T data)
	{
		var response = await _http.PostAsJsonAsync(
			$"api/{endpoint}", data);

		await ValidateResponse(response);
	}

	public async Task UpdateAsync<T>(
		string endpoint, int id, T data)
	{
		var response = await _http.PutAsJsonAsync(
			$"api/{endpoint}/{id}", data);

		await ValidateResponse(response);
	}

	public async Task DeleteAsync(string endpoint, int id)
	{
		var response = await _http.DeleteAsync(
			$"api/{endpoint}/{id}");

		await ValidateResponse(response);
	}

	private static async Task ValidateResponse(
		HttpResponseMessage response)
	{
		if (!response.IsSuccessStatusCode)
		{
			var message = await response.Content
				.ReadAsStringAsync();

			throw new Exception(
				string.IsNullOrWhiteSpace(message)
					? "No se pudo completar la operación."
					: message);
		}
	}
}
