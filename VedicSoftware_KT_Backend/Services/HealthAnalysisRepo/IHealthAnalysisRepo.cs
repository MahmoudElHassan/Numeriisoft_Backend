namespace VedicSoftware_KT_Backend;

public interface IHealthAnalysisRepo
{
    Task<ReadHealthAnalysis> Name_HealthAnalysis(HealthAnalysisDTO healthAnalysis);
}
