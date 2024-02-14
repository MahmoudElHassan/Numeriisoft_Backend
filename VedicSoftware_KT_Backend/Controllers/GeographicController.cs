using Microsoft.AspNetCore.Mvc;

namespace VedicSoftware_KT_Backend;

[Route("api/")]
[ApiController]
public class GeographicController : Controller
{
    #region Field
    private readonly IGeographicRepo _geographicRepo;
    private readonly IPanchangRepo _panchangRepo;
    #endregion

    #region Ctor
    public GeographicController(IGeographicRepo geographicRepo, IPanchangRepo panchangRepo)
    {
        _geographicRepo = geographicRepo;
        _panchangRepo = panchangRepo;
    }
    #endregion

    #region Controllers
    // GET: api/GetAllGeographic
    [HttpGet("GetAllGeographic")]
    public async Task<ActionResult<IEnumerable<ReadGeographicDTO>>> GetGeographic()
    {
        try
        {
            return await Task.FromResult(_geographicRepo.GetAll().Result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }
    }

    // GET: api/GetGeographicById/5
    [HttpGet("GetGeographicById/{id}")]
    public async Task<ActionResult<ReadGeographicDTO>> GetGeographicById(Guid id)
    {
        try
        {
            var geographic = _geographicRepo.GetById(id).Result;

            if (geographic is null)
                return NotFound();

            return await Task.FromResult(geographic);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }

    }

    // GET: api/GetPanchangById/"30/12/2024"
    [HttpGet("GetPanchangById/{id}")]
    public async Task<ActionResult<Panchang>> GetPanchangById(string id)
    {
        try
        {
            var panchang = _panchangRepo.GetById(id).Result;

            if (panchang is null)
                return NotFound();

            return await Task.FromResult(panchang);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }


    }


    // POST: api/AddGeographic
    [HttpPost("AddGeographic")]
    public ActionResult<ReadGeographicDTO> AddGeographic(AddGeographicDTO geographic)
    {
        try
        {
            var readGeographicDto = _geographicRepo.Add(geographic).Result;

            return CreatedAtAction("GetGeographicById", new { id = readGeographicDto.GeographicId }, readGeographicDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }
       
    }

    // PUT: api/EditGeographic
    [HttpPut("EditGeographic")]
    public async Task<IActionResult> EditGeographic(UpdateGeographicDTO geographic)
    {
        try
        {
            var geographicDTO = _geographicRepo.Edit(geographic).Result;

            if (geographicDTO)
                return await Task.FromResult(Ok(geographic));

            return await Task.FromResult(NotFound());
        }
       catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }

    }

    // DELETE: api/DeleteGeographic/5
    [HttpDelete("DeleteGeographic/{id}")]
    public async Task<IActionResult> DeleteGeographic(Guid id)
    {
        try
        {
            _geographicRepo.DeleteById(id);
            return await Task.FromResult(Ok());
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }

    }

    #endregion

}
