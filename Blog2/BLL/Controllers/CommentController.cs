using AutoMapper;
using Blog2.BLL.Services.IServices;
using Blog2.BLL.ViewModels.Comments;
using Blog2.DAL.Models;
using Blog2.DAL.Repositories.IRepositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Blog2.BLL.Controllers
{
    public class CommentController : Controller
    {
        private IMapper _mapper;
        private ICommentRepository _commentRepo;
        private ICommentService _commentService;
        private readonly UserManager<User> _userManager;

        public CommentController(IMapper mapper, ICommentRepository commentRepo, ICommentService commentService, UserManager<User> userManager)
        {
            _mapper = mapper;
            _commentRepo = commentRepo;
            _commentService = commentService;
            _userManager = userManager;
        }

        /// <summary>
        /// Отображает форму для создания нового комментария.
        /// </summary>
        /// <param name="postId">ID поста, к которому будет добавлен комментарий.</param>
        /// <returns>Представление формы создания комментария.</returns>
        [HttpGet]
        [Route("Comment/CreateComment")]
        public IActionResult CreateComment(Guid postId)
        {
            var model = new CommentCreateViewModel() { PostId = postId };
            return View(model);
        }
        /// <summary>
        /// Обрабатывает отправку формы создания комментария.
        /// </summary>
        /// <param name="model">Модель с данными комментария.</param>
        /// <param name="PostId">ID поста, к которому привязывается комментарий (передается в маршруте).</param>
        /// <returns>Перенаправляет на главную страницу.</returns>

        [HttpPost]
        [Route("Comment/CreateComment")]
        public async Task<IActionResult> CreateComment(CommentCreateViewModel model, Guid PostId)
        {
            model.PostId = PostId;
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var post = _commentService.CreateComment(model, new Guid(user.Id));
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Отображает форму для редактирования существующего комментария.
        /// </summary>
        /// <param name="id">ID комментария для редактирования.</param>
        /// <returns>Представление формы редактирования.</returns>
        [Route("Comment/Edit")]
        [HttpGet]
        public IActionResult EditComment(Guid id)
        {
            var view = new CommentEditViewModel { Id = id };
            return View(view);
        }

        /// <summary>
        /// Обрабатывает отправку формы редактирования комментария.
        /// Требует авторизации.
        /// </summary>
        /// <param name="model">Модель с измененными данными комментария.</param>
        /// <returns>Перенаправляет на главную страницу в случае успеха, иначе возвращает форму с ошибкой.</returns>
        [Authorize]
        [Route("Comment/Edit")]
        [HttpPost]
        public async Task<IActionResult> EditComment(CommentEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                await _commentService.EditComment(model);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Некорректные данные");
                return View(model);
            }
        }

        /// <summary>
        /// Удаляет комментарий (GET-запрос для подтверждения/быстрого удаления).
        /// </summary>
        /// <param name="id">ID комментария для удаления.</param>
        /// <param name="confirm">Флаг, указывающий на немедленное удаление (по умолчанию true).</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [HttpGet]
        [Route("Comment/Remove")]
        public async Task<IActionResult> RemoveComment(Guid id, bool confirm = true)
        {
            if (confirm)
                await RemoveComment(id);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Удаляет комментарий (предпочтительный HTTP DELETE).
        /// </summary>
        /// <param name="id">ID комментария для удаления.</param>
        /// <returns>Перенаправляет на главную страницу.</returns>
        [HttpDelete]
        [Route("Comment/Remove")]
        public async Task<IActionResult> RemoveComment(Guid id)
        {
            await _commentService.RemoveComment(id);
            return RedirectToAction("Index", "Home");
        }
    }
}
