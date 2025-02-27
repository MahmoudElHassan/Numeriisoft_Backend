namespace VedicSoftware_KT_Backend;

public interface IMatchMakingRepo
{
    Task<ReadMatchMaking> GetMatcMaking(AddMatchMaking matchMaking);
}
