using Microsoft.AspNetCore.Mvc;

namespace VedicSoftware_KT_Backend;

[Route("api/")]
[ApiController]
public class GeographicController : Controller
{
    #region Field
    private readonly IGeographicRepo _geographicRepo;
    private readonly IPanchangRepo _panchangRepo;
    private readonly IPhoneNumberRepo _phoneNumberRepo;
    #endregion

    #region Ctor
    public GeographicController(
        IGeographicRepo geographicRepo,
        IPanchangRepo panchangRepo,
        IPhoneNumberRepo phoneNumberRepo)
    {
        _geographicRepo = geographicRepo;
        _panchangRepo = panchangRepo;
        _phoneNumberRepo = phoneNumberRepo;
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
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }

    }

    [HttpPost("PhoneNumber")]
    public ActionResult<PhoneNumber> PhoneNumber(string phoneNumber)
    {
        try
        {
            return _phoneNumberRepo.AddPhoneNumber(phoneNumber).Result;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }

    }

    #endregion

}
