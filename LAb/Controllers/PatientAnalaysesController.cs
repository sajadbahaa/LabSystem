using LAB_Buisness.DTOs;
using LAB_Buisness.Services;
using LAB_DataAccess.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LAb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientAnalaysesController : ControllerBase
    {
        private readonly AnalycesPatientsService _patientanalyseService;

        public PatientAnalaysesController(AnalycesPatientsService patientanalyseService)
        {
            _patientanalyseService = patientanalyseService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var patientanalyses = await _patientanalyseService.GetAllAsync();
            return patientanalyses.Count() > 0 ? Ok(patientanalyses) : NotFound("No Orders found");
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var patientana = await _patientanalyseService.GetByIdAsync(id);
            if (patientana == null)
                return NotFound("patientAnalayse Not Found!");

            return Ok(patientana);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddNewOne([FromBody] AnalzePatientDtos dto,int OrderID)
        
        {

            int? NewID = await _patientanalyseService.AddSubOrderAnalyzePatientAsync(dto,OrderID );

            if (NewID == null)
                return BadRequest("Failed to add Analyze Patient ");

            return Ok(new { AnalyzePatientID = NewID.Value });
        }




        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update([FromBody] ReplaceAnalzePatientDtos dto, int id)
        {
            bool isUpdated = await _patientanalyseService.UpdateAnalzeForAnalyzePatientAsync(dto, id);

            if (!isUpdated)
                return NotFound("Failled Replace Analyse ID  ");

            return Ok("Analyse ID Replaced  successfully");
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patientanalyseService.DeleteAnalyzePatientAsync(id);

            if (!isDeleted)
                return NotFound("PatientAnalayse not found");

            return Ok("PatientAnalayse deleted successfully");
        }
    }
}
