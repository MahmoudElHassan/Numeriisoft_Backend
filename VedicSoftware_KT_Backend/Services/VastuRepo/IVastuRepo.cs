namespace VedicSoftware_KT_Backend;

public interface IVastuRepo
{
    ReadVastuDTO AddVastu(AddVastuDTO vastuDTO);
    ReadInteriorDTO AddInterior(AddInteriorDTO interiorDTO);
    ReadVastuAreaDTO AddVastuArea(AddVastuAreaDTO vastuAreaDTO);
}
