using AutoMapper;
using FakeItEasy;
using FluentAssertions;
using VedicSoftware_KT_Backend;

namespace VedicSoftware_KT_XUnitTest;

public class GeographicUnitTest
{
    #region Fields
    private readonly IGeographicRepo _geographicRepo;
    private readonly IMapper _mapper;
    #endregion

    #region Ctor
    public GeographicUnitTest()
    {
        _geographicRepo = A.Fake<IGeographicRepo>();
        _mapper = A.Fake<IMapper>();
    }
    #endregion

    #region Tests

    [Fact]
    public void AddNewGeo_CalulateRestOfDB_ReturnReadDTO()
    {
        var addGeographicDTO = A.Fake<AddGeographicDTO>();
        var dataMapping = _mapper.Map<Geographic>(addGeographicDTO);
        var result = _mapper.Map<Geographic>(dataMapping);

        var geographic = A.CallTo(() => _geographicRepo.Add(addGeographicDTO)).Returns(result);

        geographic.Should().NotBeNull();
        geographic.Equals(new Geographic());
        dataMapping.TimeZone.CompareTo(addGeographicDTO.TimeZone);
        dataMapping.Vara.Should().ToString();
        dataMapping.Rahu_Kaal.Should().NotContainNulls();
    }

    #endregion
}