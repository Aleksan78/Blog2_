using AutoMapper;
using Blog2.BLL.Services.IServices;
using Blog2.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Blog2.BLL.ViewModels.User;

namespace Blog2.BLL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IAccountService _accountService;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountController> _logger;

        public AccountController(RoleManager<Role> roleManager,
                                 IMapper mapper,
                                 UserManager<User> userManager,
                                 SignInManager<User> signInManager,
                                 IAccountService accountService,
                                 ILogger<AccountController> logger)
        {
            _roleManager = roleManager;
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
            _accountService = accountService;
            _logger = logger;
        }

        /// <summary>
        /// Отображает форму для входа в учетную запись.
        /// </summary>
        /// <returns>Представление формы входа (View).</returns>       
        [Route("Account/Login")]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Обрабатывает отправку формы входа. 
        /// Осуществляет аутентификацию пользователя.
        /// </summary>
        /// <param name="model">Модель с учетными данными пользователя (логин и пароль).</param>
        /// <returns>
        /// Перенаправляет на главную страницу в случае успешного входа,
        /// иначе возвращает форму с ошибкой.
        /// </returns>
        [Route("Account/Login")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountService.Login(model);

                if (result.Succeeded)
                    return RedirectToAction("Index", "Home");
                else
                {
                    ModelState.AddModelError("", "Неправильный логин и (или) пароль");
                }
            }
            return View(model);
        }

        /// <summary>
        /// Отображает форму для регистрации новой учетной записи.
        /// </summary>
        /// <returns>Представление формы регистрации (View).</returns>
        [Route("Account/Register")]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Обрабатывает отправку формы регистрации.
        /// Создает нового пользователя и, при необходимости, назначает ему базовую роль.
        /// </summary>
        /// <param name="model">Модель с данными нового пользователя.</param>
        /// <returns>
        /// Перенаправляет на главную страницу в случае успешной регистрации,
        /// иначе возвращает форму с ошибками валидации.
        /// </returns>
        [Route("Account/Register")]
        [HttpPost]
        public async Task<IActionResult> Register(UserRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _accountService.Register(model);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Создан аккаунт - {model.Email}");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            return View(model);
        }

        /// <summary>
        /// Отображает форму для редактирования учетной записи по ID.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) пользователя для редактирования.</param>
        /// <returns>Представление формы редактирования с данными пользователя.</returns>
        [Route("Account/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> EditAccount(Guid id)
        {
            var model = await _accountService.EditAccount(id);
            return View(model);
        }

        /// <summary>
        /// Обрабатывает отправку формы редактирования учетной записи.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="model">Модель с измененными данными пользователя.</param>
        /// <returns>
        /// Перенаправляет на главную страницу в случае успеха,
        /// иначе возвращает форму редактирования с ошибками.
        /// </returns>
        [Route("Account/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> EditAccount(UserEditViewModel model)
        {
            var result = await _accountService.EditAccount(model);

            if (result.Succeeded)
            {
                _logger.LogDebug($"Аккаунт - {model.UserName} был изменен");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", $"{result.Errors.First().Description}");
                return View(model);
            }
        }

        /// <summary>
        /// Удаляет учетную запись пользователя. 
        /// Используется как GET-запрос для подтверждения (если confirm=true).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) пользователя для удаления.</param>
        /// <param name="confirm">Флаг, указывающий на немедленное удаление (по умолчанию true).</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Account/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> RemoveAccount(Guid id, bool confirm = true)
        {
            if (confirm)
                await RemoveAccount(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет учетную запись пользователя. (POST-метод для безопасного удаления).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) пользователя для удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Account/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> RemoveAccount(Guid id)
        {
            await _accountService.RemoveAccount(id);
            _logger.LogDebug($"Remove account {id}");

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Выход из учетной записи (Logout).
        /// </summary>
        /// <param name="id">Не используется, но сохранено в сигнатуре.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Account/Logout")]
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> LogoutAccount(Guid id)
        {
            await _accountService.LogoutAccount();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Получает список всех учетных записей.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <returns>Представление со списком пользователей.</returns>
        [Route("Account/Get")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> GetAccounts()
        {
            var users = await _accountService.GetAccounts();

            return View(users);
        }
    }
}
