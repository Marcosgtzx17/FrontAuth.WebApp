using FrontAuth.WebApp.Helpers;
using FrontAuth.WebApp.DTOs.UsuarioDTOs;
using FrontAuth.WebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace FrontAuth.WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly ApiService _apiService;

        public UsuarioController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // Listar usuarios
        public async Task<IActionResult> Index()
{
    var token = AuthHelper.ObtenerToken(User); // tu helper para JWT
    var usuarios = await _apiService.GetAllAsyn<UsuarioDTO>("User/usuarios", token);
    return View(usuarios);
}
    }
}