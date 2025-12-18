using AutoMapper;
using Blog2.BLL.Services.IServices;
using Blog2.BLL.ViewModels.Roles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog2.BLL.Controllers
{
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly ILogger<RoleController> _logger;
        private IMapper _mapper;
        public RoleController(IMapper mapper, IRoleService roleService, ILogger<RoleController> logger)
        {
            _mapper = mapper;
            _roleService = roleService;
            _logger = logger;
        }

        /// <summary>
        /// Отображает форму для создания новой роли.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <returns>Представление формы создания роли.</returns>
        [Route("Role/Create")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public IActionResult CreateRole()
        {
            return View();
        }

        /// <summary>
        /// Обрабатывает отправку формы создания роли.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="model">Модель с данными новой роли.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха, иначе возвращает форму с ошибкой.</returns>
        [Route("Role/Create")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> CreateRole(RoleCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var roleId = await _roleService.CreateRole(model);
                _logger.LogInformation($"Созданна роль - {model.Name}");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View(model);
            }
        }

        /// <summary>
        /// Отображает форму для редактирования существующей роли по ID.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID роли для редактирования.</param>
        /// <returns>Представление формы редактирования.</returns>
        [Route("Role/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public IActionResult EditRole(Guid id)
        {
            var view = new RoleEditViewModel { Id = id };
            return View(view);
        }

        /// <summary>
        /// Обрабатывает отправку формы редактирования роли.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="model">Модель с измененными данными роли.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха, иначе возвращает форму с ошибкой.</returns>
        [Route("Role/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> EditRole(RoleEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _roleService.EditRole(model);
                _logger.LogDebug($"Измененна роль - {model.Name}");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View(model);
            }
        }

        /// <summary>
        /// Удаляет роль (GET-запрос для подтверждения/быстрого удаления).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID роли для удаления.</param>
        /// <param name="isConfirm">Флаг подтверждения удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Role/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> RemoveRole(Guid id, bool isConfirm = true)
        {
            if (isConfirm)
                await RemoveRole(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет роль (POST-запрос для безопасного удаления).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID роли для удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Role/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> RemoveRole(Guid id)
        {
            await _roleService.RemoveRole(id);
            _logger.LogDebug($"Удаленна роль - {id}");
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Получает и отображает список всех ролей.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <returns>Представление со списком ролей.</returns>
        [Route("Role/GetRoles")]
        [HttpGet]
        [Authorize(Roles = "Администратор, Модератор")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleService.GetRoles();
            return View(roles);
        }
    }
}
