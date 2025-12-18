using AutoMapper;
using Blog2.BLL.Services.IServices;
using Blog2.BLL.ViewModels.Posts;
using Blog2.DAL.Models;
using Blog2.DAL.Repositories.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Blog2.BLL.Controllers
{
    public class PostController : Controller
    {
        private readonly IPostRepository _repo;
        private readonly IPostService _postService;
        private readonly ITagRepository _tagRepo;
        private readonly UserManager<User> _userManager;
        private IMapper _mapper;

        public PostController(ITagRepository tagRepository, IPostRepository repo, IMapper mapper, IPostService postService, UserManager<User> userManager)
        {
            _tagRepo = tagRepository;
            _repo = repo;
            _mapper = mapper;
            _postService = postService;
            _userManager = userManager;
        }

        /// <summary>
        /// Отображает детальную страницу конкретного поста по его ID.
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) поста.</param>
        /// <returns>Представление поста с его содержимым и комментариями.</returns>
        [Route("Post/Show")]
        [HttpGet]
        public async Task<IActionResult> ShowPost(Guid id)
        {
            var post = await _postService.ShowPost(id);
            return View(post);
        }

        /// <summary>
        /// Отображает форму для создания нового поста.
        /// Требует авторизации.
        /// </summary>
        /// <returns>Представление формы создания поста, включая список доступных тегов.</returns>
        [Route("Post/Create")]
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> CreatePost()
        {
            var model = await _postService.CreatePost();

            return View(model);
        }

        /// <summary>
        /// Обрабатывает отправку формы создания поста.
        /// Требует авторизации.
        /// </summary>
        /// <param name="model">Модель с данными нового поста.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха или возвращает форму с ошибкой валидации.</returns>
        [Route("Post/Create")]
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePost(PostCreateViewModel model)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            model.AuthorId = user.Id;

            if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.Body))
            {
                ModelState.AddModelError("", "Не все поля заполненны");
                return View(model);
            }

            var postId = await _postService.CreatePost(model);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Отображает форму для редактирования существующего поста по ID.
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) поста для редактирования.</param>
        /// <returns>Представление формы редактирования с текущими данными поста.</returns>
        [Route("Post/Edit")]
        [HttpGet]
        public async Task<IActionResult> EditPost(Guid id)
        {
            var model = await _postService.EditPost(id);

            return View(model);
        }

        /// <summary>
        /// Обрабатывает отправку формы редактирования поста.
        /// Требует авторизации.
        /// </summary>
        /// <param name="model">Модель с измененными данными поста.</param>
        /// <param name="Id">Уникальный идентификатор (GUID) поста.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха или возвращает форму с ошибкой валидации.</returns>
        [Authorize]
        [Route("Post/Edit")]
        [HttpPost]
        public async Task<IActionResult> EditPost(PostEditViewModel model, Guid Id)
        {
            if (string.IsNullOrEmpty(model.Title) || string.IsNullOrEmpty(model.Body))
            {
                ModelState.AddModelError("", "Не все поля заполненны");
                return View(model);
            }

            await _postService.EditPost(model, Id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет пост (GET-запрос для подтверждения/быстрого удаления).
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) поста для удаления.</param>
        /// <param name="confirm">Флаг, указывающий на немедленное удаление (по умолчанию true).</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [HttpGet]
        [Route("Post/Remove")]
        public async Task<IActionResult> RemovePost(Guid id, bool confirm = true)
        {
            if (confirm)
                await RemovePost(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет пост (POST-запрос для безопасного удаления).
        /// </summary>
        /// <param name="id">Уникальный идентификатор (GUID) поста для удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [HttpPost]
        [Route("Post/Remove")]
        public async Task<IActionResult> RemovePost(Guid id)
        {
            await _postService.RemovePost(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Получает и отображает список всех постов.
        /// </summary>
        /// <returns>Представление со списком постов.</returns>
        [HttpGet]
        [Route("Post/Get")]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _postService.GetPosts();

            return View(posts);
        }
    }
}
