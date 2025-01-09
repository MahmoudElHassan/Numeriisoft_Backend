namespace VedicSoftware_KT_Backend;

public class MuhuratRepo : IMuhuratRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public MuhuratRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion

    public MuhuratDTO GetMuhurat(string moonNakshatra, string tithi, string varaa, string yoga, string karanFirst, string karanSecond)
    {
        try
        {
            var dbModel = new MuhuratDTO();

            string[] muhuratMatch = new string[11], comment1 = new string[11], comment2 = new string[11];

            string[] eventsNames = dbModel.events_Name;

            for (int i = 0; i < 11; i++)
            {
                List<string> returns = new(AddMuhurat(eventsNames[i], moonNakshatra, tithi, varaa, yoga, karanFirst, karanSecond).Result);

                if (returns[2] == "")
                {
                    muhuratMatch[i] = "Yes, favourable for " + eventsNames[i];
                    comment1[i] = returns[0];
                    comment2[i] = returns[1];
                }
                else
                {
                    muhuratMatch[i] = "No, not favourable for " + eventsNames[i];
                    comment1[i] = returns[2];
                }

            }

            dbModel.muhurat_Match = muhuratMatch;
            dbModel.comments1 = comment1;
            dbModel.comments2 = comment2;

            return dbModel;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }

    }

    private async Task<string[]> AddMuhurat(string eventName, string moonNakshatra, string tithi, string varaa, string yoga, string karanFirst, string karanSecond)
    {
        try
        {
            string comments = "";
            string[] results = new string[3];

            var dbMuhurat = _context.Set<Muhurat>().Where(e => e.EventsName.Contains(eventName)).FirstOrDefault();

            bool moonMatch = FindMatch(dbMuhurat.MoonNakshatra, moonNakshatra);
            if (moonMatch == false) comments += "Moon Nakshtra, ";

            bool tithiMatch = FindMatch(dbMuhurat.Tithi, tithi);
            if (tithiMatch == false) comments += "Tithi, ";

            bool varaMatch = FindMatch(dbMuhurat.Vaara, varaa);
            if (varaMatch == false) comments += "Varaa, ";

            bool yogaMatch = FindMatch(dbMuhurat.Yoga, yoga);
            if (yogaMatch == false) comments += "Yoga, ";

            bool karanFirstMatch = FindMatch(dbMuhurat.Karana, karanFirst);
            bool karanSecondMatch = FindMatch(dbMuhurat.Karana, karanSecond);
            if (karanFirstMatch == false)
            {
                if (karanSecondMatch == false) comments += "Karana, ";
            }

            if (comments != "") comments += "is not match.";


            results[0] = dbMuhurat.Comments1;
            results[1] = dbMuhurat.Comments2;
            results[2] = comments;

            return await Task.FromResult(results);
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }

    }

    private bool FindMatch(string prop, string value)
    {
        bool result = true;

        if (prop != "")
        {
            if (prop.Contains(value)) result = true;
            else result = false;
        }

        return result;
    }
}
