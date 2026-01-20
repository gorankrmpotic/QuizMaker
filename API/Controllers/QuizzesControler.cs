using Contract.DTOs;
using Contract.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Model.Entities;

namespace API.Controllers
{
    [Route("api/quizzes")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _quizService;
        private readonly IQuizExportService _quizExportService;        
        
        public QuizzesController(IQuizService quizService, IQuizExportService quizExportService)
        {
            _quizService = quizService;
            _quizExportService = quizExportService;            
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<QuizDto>>> GetAllAsync([FromQuery] PaginationFilter filter)
        {
            var pagedQuizzes = await _quizService.GetAllQuizzesAsync(filter);
            return Ok(pagedQuizzes);
        }

        [HttpGet("{id}", Name = "GetByIdAsync")]
        public async Task<ActionResult<Quiz>> GetByIdAsync(int id)
        {
            var quiz = await _quizService.GetQuizByIdAsync(id);
            if (quiz == null)
            {
                return NotFound();
            }
            return Ok(quiz);
        }

        [HttpPost]
        public async Task<ActionResult<Quiz>> CreateAsync([FromBody] CreateUpdateQuizDto quiz)            
        {
            var createdQuiz = await _quizService.CreateQuizAsync(quiz);
            return CreatedAtRoute(nameof(GetByIdAsync), new { id = createdQuiz.ID }, createdQuiz);
        }

        [HttpPut(("id"))]
        public async Task<ActionResult<Quiz>> UpdateAsync(int id, [FromBody] CreateUpdateQuizDto quiz)
        {
            var updated = await _quizService.UpdateQuizAsync(id, quiz);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuizAsync(int id)
        {
            var deleted = await _quizService.DeleteQuizAsync(id);
            if (!deleted)
            {
                return NotFound();
            }            
            return NoContent();
        }

        [HttpGet("formats")]
        public IActionResult GetFormats()
        {            
            return Ok(_quizExportService.GetAvailableFormats());
        }

        [HttpPost("{id}/export/{format}")]
        public async Task<IActionResult> ExportAsync(int id, string format)
        {
            var quiz = await _quizService.GetQuizByIdAsync(id);
            if (quiz == null)
            {
                return NotFound();
            }
            var exportedData = _quizExportService.Export(quiz, format);

            return File(exportedData.FileContent, exportedData.ContentType, exportedData.FileName);

        }
    }
}
