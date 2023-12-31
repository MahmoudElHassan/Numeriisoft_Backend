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
    public void GetAllGeo_MappingDB_ReturnsListOfDB()
    {
        var readGeographicDTO = A.Fake<List<ReadGeographicDTO>>();
        var dataMapping = _mapper.Map<List<Geographic>>(readGeographicDTO);

        var geographic = A.CallTo(() => _geographicRepo.GetAll());

        geographic.Should().NotBeNull();
        geographic.Equals(dataMapping);
    }

    [Fact]
    public void AddNewGeo_CalulateRestOfDB_ReturnReadDTO()
    {
        var addGeographicDTO = A.Fake<AddGeographicDTO>();
        var dataMapping = _mapper.Map<Geographic>(addGeographicDTO);
        var result = _mapper.Map<ReadGeographicDTO>(dataMapping);

        var geographic = A.CallTo(() => _geographicRepo.Add(addGeographicDTO)).Returns(result);

        geographic.Should().NotBeNull();
        geographic.Equals(new ReadGeographicDTO());
        dataMapping.TimeZone.CompareTo(addGeographicDTO.TimeZone);
        //geographic.Should().BeEquivalentTo(dataMapping);
        //geographic.TimeZone.Should().BeSameDateAs(addGeographicDTO.TimeZone);
    }

    [Fact]
    public void UpdateGeo_SaveAllNewDB_ReturnTrue()
    {
        var updateGeographicDTO = A.Fake<UpdateGeographicDTO>();
        var dataMapping = _mapper.Map<Geographic>(updateGeographicDTO);

        var geographic = A.CallTo(() => _geographicRepo.Update(updateGeographicDTO)).Returns(true);

        geographic.Should().NotBeNull();
        geographic.Equals(updateGeographicDTO); 
        //geographic.Should().NotBe(false);
    }

    [Fact]
    public void DeleteGeo_SoftDelete_NonReturns()
    {
        //Guid id = Guid.Parse("e3070c75-7f5b-415d-9647-471040d4c5a1");
        var readGeographicDTO = A.Fake<ReadGeographicDTO>();
        var dataMapping = _mapper.Map<Geographic>(readGeographicDTO);

        var geographic = A.CallTo(() => _geographicRepo.DeleteById(dataMapping.GeographicId));

        geographic.Should().NotBeNull();
        dataMapping.IsDelete.Should().BeFalse();
        //call.Should().NotBeNull();
        //call.Equals(mapping.IsDelete == true);
    }

    #endregion
}