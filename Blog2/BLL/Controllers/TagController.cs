using AutoMapper;
using Blog2.BLL.Services.IServices;
using Blog2.BLL.ViewModels.Tags;
using Blog2.DAL.Repositories.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Blog2.BLL.Controllers
{
    public class TagController : Controller
    {
        private readonly ITagService _tagService;
        private readonly ILogger<TagController> _logger;
        private IMapper _mapper;
        public TagController(IMapper mapper, ITagService tagService, ILogger<TagController> logger)
        {
            _mapper = mapper;
            _tagService = tagService;
            _logger = logger;
        }

        /// <summary>
        /// Отображает форму для создания нового тега.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <returns>Представление формы создания тега.</returns>
        [Route("Tag/Create")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public IActionResult CreateTag()
        {
            return View();
        }

        /// <summary>
        /// Обрабатывает отправку формы создания тега.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="model">Модель с данными нового тега.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха, иначе возвращает форму с ошибкой.</returns>
        [Route("Tag/Create")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> CreateTag(TagCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var tagId = _tagService.CreateTag(model);
                _logger.LogInformation($"Создан тег - {model.Name}");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View(model);
            }
        }

        /// <summary>
        /// Отображает форму для редактирования существующего тега по ID.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID тега для редактирования.</param>
        /// <returns>Представление формы редактирования.</returns>
        [Route("Tag/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public IActionResult EditTag(Guid id)
        {
            var view = new TagEditViewModel { Id = id };
            return View(view);
        }

        /// <summary>
        /// Обрабатывает отправку формы редактирования тега.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="model">Модель с измененными данными тега.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха, иначе возвращает форму с ошибкой.</returns>        
        [Route("Tag/Edit")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> EditTag(TagEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _tagService.EditTag(model);
                _logger.LogDebug($"Изменен тег - {model.Name}");
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View(model);
            }
        }

        /// <summary>
        /// Удаляет тег (GET-запрос для подтверждения/быстрого удаления).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID тега для удаления.</param>
        /// <param name="isConfirm">Флаг подтверждения удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Tag/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> RemoveTag(Guid id, bool isConfirm = true)
        {
            if (isConfirm)
                await RemoveTag(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет тег (POST-запрос для безопасного удаления).
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <param name="id">ID тега для удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [Route("Tag/Remove")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpPost]
        public async Task<IActionResult> RemoveTag(Guid id)
        {
            await _tagService.RemoveTag(id);
            _logger.LogDebug($"Удаленн тег - {id}");
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Получает и отображает список всех тегов.
        /// Доступно только для Администратора и Модератора.
        /// </summary>
        /// <returns>Представление со списком тегов.</returns>
        [Route("Tag/Get")]
        [Authorize(Roles = "Администратор, Модератор")]
        [HttpGet]
        public async Task<IActionResult> GetTags()
        {
            var tags = await _tagService.GetTags();
            return View(tags);
        }
    }
}
