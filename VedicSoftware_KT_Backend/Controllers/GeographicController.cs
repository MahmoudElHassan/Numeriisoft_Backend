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
    private readonly IVastuRepo _vastuRepo;
    private readonly IHealthAnalysisRepo _healthAnalysis;
    private readonly IMatchMakingRepo _matchMaking;
    #endregion

    #region Ctor
    public GeographicController(
        IGeographicRepo geographicRepo,
        IPanchangRepo panchangRepo,
        IPhoneNumberRepo phoneNumberRepo,
        IVastuRepo vastuRepo,
        IHealthAnalysisRepo healthAnalysis,
        IMatchMakingRepo matchMaking)
    {
        _geographicRepo = geographicRepo;
        _panchangRepo = panchangRepo;
        _phoneNumberRepo = phoneNumberRepo;
        _vastuRepo = vastuRepo;
        _healthAnalysis = healthAnalysis;
        _matchMaking = matchMaking;
    }
    #endregion

    #region Controllers

    // GET: api/GetPanchangById/"30/12/2024"
    [HttpGet("GetPanchangById/")]
    public async Task<ActionResult<PanchangDTO>> GetPanchangById(string date)
    {
        try
        {
            return await Task.FromResult(_panchangRepo.GetById(date).Result);
            //var panchang = _panchangRepo.GetById(id).Result;

            ////if (panchang is null)
            ////    return NotFound();

            //return panchang;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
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

    // POST: api/AdditionalPanchang
    [HttpPost("AdditionalPanchang")]
    public ActionResult<AdditionalPanchang> AdditionalPanchang(AdditionalPanchangDTO panchangDTO)
    {
        try
        {
            return _geographicRepo.AdditionalPanchang(panchangDTO).Result;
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

    [HttpPost("FivePhoneNumber")]
    public ActionResult<FivePhoneNumbersReturn> FivePhoneNumber(FivePhoneNumbers fivePhoneNumbers)
    {
        try
        {
            return _phoneNumberRepo.AddFivePhoneNumber(fivePhoneNumbers).Result;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    [HttpPost("Vastu")]
    public ActionResult<ReadVastuDTO> Vastu(AddVastuDTO vastuDTO)
    {
        try
        {
            return _vastuRepo.AddVastu(vastuDTO);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    [HttpPost("InteriorVastu")]
    public ActionResult<ReadInteriorDTO> InteriorVastu(AddInteriorDTO interiorDTO)
    {
        try
        {
            return _vastuRepo.AddInterior(interiorDTO);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    [HttpPost("VastuArea")]
    public ActionResult<ReadVastuAreaDTO> VastuArea(AddVastuAreaDTO vastuAreaDTO)
    {
        try
        {
            return _vastuRepo.AddVastuArea(vastuAreaDTO);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    [HttpPost("Name_HealthAnalysis")]
    public ActionResult<ReadHealthAnalysis> healthAnalysis(HealthAnalysisDTO healthAnalysisDTO)
    {
        try
        {
            return _healthAnalysis.Name_HealthAnalysis(healthAnalysisDTO).Result;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    [HttpPost("MatchMaking")]
    public ActionResult<ReadMatchMaking> MatchMaking(AddMatchMaking matchMaking)
    {
        try
        {
            return _matchMaking.GetMatcMaking(matchMaking).Result;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }
    #endregion

}
