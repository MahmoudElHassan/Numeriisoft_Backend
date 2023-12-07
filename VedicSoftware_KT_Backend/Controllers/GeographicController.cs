using Microsoft.AspNetCore.Mvc;

namespace VedicSoftware_KT_Backend;

[Route("api/")]
[ApiController]
public class GeographicController : Controller
{
    #region Field
    private readonly IGeographicRepo _geographicRepo;
    #endregion

    #region Ctor
    public GeographicController(IGeographicRepo geographicRepo)
    {
        _geographicRepo = geographicRepo;
    }
    #endregion

    #region Method
    // GET: api/GetAllGeographic
    [HttpGet("GetAllGeographic")]
    public ActionResult<IEnumerable<ReadGeographicDTO>> GetGeographic()
    {
        return _geographicRepo.GetAll();
    }

    // GET: api/GetGeographicById/5
    [HttpGet("GetGeographicById/{id}")]
    public ActionResult<ReadGeographicDTO> GetGeographicById(Guid id)
    {
        var geographic = _geographicRepo.GetById(id);

        if (geographic is null)
        {
            return NotFound();
        }

        return geographic;
    }


    // POST: api/AddGeographic
    [HttpPost("AddGeographic")]
    public ActionResult<ReadGeographicDTO> AddGeographic(AddGeographicDTO geographic)
    {
        var readGeographicDto = _geographicRepo.Add(geographic);

        return CreatedAtAction("GetGeographicById", new { id = readGeographicDto.GeographicId }, readGeographicDto);
    }

    // PUT: api/EditGeographic
    [HttpPut("EditGeographic")]
    public IActionResult EditGeographic(UpdateGeographicDTO geographic)
    {
        var geographicDTO = _geographicRepo.Update(geographic);

        if (geographicDTO)
        {
            return Ok(geographic);
        }

        return NotFound();
    }

    // DELETE: api/DeleteGeographic/5
    [HttpDelete("DeleteGeographic/{id}")]
    public IActionResult DeleteGeographic(Guid id)
    {
        _geographicRepo.DeleteById(id);

        return NoContent();
    }

    #endregion

}
