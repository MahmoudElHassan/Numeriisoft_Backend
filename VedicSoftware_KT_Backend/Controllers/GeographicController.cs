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
    public ActionResult<Geographic> AddGeographic(AddGeographicDTO geographic)
    {
        try
        {
            return _geographicRepo.Add(geographic).Result;

            //var readGeographicDto = _geographicRepo.Add(geographic).Result;

            //return CreatedAtAction("GetGeographicById", new { id = readGeographicDto.GeographicId }, readGeographicDto);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace);
        }

    }

    #endregion

}
