using Contract.DTOs;
using Contract.Services;
using Microsoft.AspNetCore.Mvc;
using Model.Entities;

namespace API.Controllers
{
    [Route("api/questions")]
    [ApiController]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet("search")]
        public async Task<ActionResult<PagedResultDto<Question>>> SearchQuestionsAsync([FromQuery] QuestionFilter filter)
        {
            var pagedQuestions = await _questionService.SearchQuestions(filter);
            return Ok(pagedQuestions);
        }

    }
}
