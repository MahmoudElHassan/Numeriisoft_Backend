using Newtonsoft.Json.Linq;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VedicSoftware_KT_Backend;

public class VastuRepo : IVastuRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public VastuRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion

    #region Method
    public ReadVastuDTO AddVastu(AddVastuDTO vastuDTO)
    {
        var dbVastu = new ReadVastuDTO();

        dbVastu.Direction = vastuDTO.Direction;
        dbVastu.Area = vastuDTO.Area;

        // Averege => SUM(Area) / 16
        decimal average = 0;
        average = dbVastu.Area.Sum() / 16;
        decimal[] Average = Enumerable.Repeat(average, 16).ToArray();

        // Upper Limit => ((MAX(Area) - Average) / 2 ) + Average
        decimal upperLimit = ((dbVastu.Area.Max() - average) / 2) + average;
        decimal[] Upper_Limit = Enumerable.Repeat(upperLimit, 16).ToArray();

        // Lower Limit => ((Average - MIN(Area)) / 2) + MIN(Area)
        decimal lowerLimit = ((average - dbVastu.Area.Min()) / 2) + dbVastu.Area.Min();
        decimal[] Lower_Limit = Enumerable.Repeat(lowerLimit, 16).ToArray();

        dbVastu.Average_Upper_Lower = new decimal[][] { Average, Upper_Limit, Lower_Limit };

        return dbVastu;
    }

    public ReadInteriorDTO AddInterior(AddInteriorDTO interiorDTO)
    {
        var dbInterior = new ReadInteriorDTO();

        dbInterior.Category = interiorDTO.Category;
        dbInterior.HouseholdEntity = interiorDTO.HouseholdEntity;
        dbInterior.Direction = interiorDTO.Direction;

        var data = _context.Set<VastuInteriors>().Where(db =>
            db.Category.ToLower().Contains(dbInterior.Category.ToLower()) &&
            db.HouseholdEntity.ToLower().Contains(dbInterior.HouseholdEntity.ToLower()) &&
            db.Directions.ToUpper().Contains(dbInterior.Direction.ToUpper()))
            .Select(x => x).FirstOrDefault();

        dbInterior.Impact = data.Impact;
        dbInterior.Results = data.Results;
        dbInterior.Remedies = data.Remedies;

        return dbInterior;
    }

    public ReadVastuAreaDTO AddVastuArea(AddVastuAreaDTO vastuAreaDTO)
    {
        var dbVastuArea = new ReadVastuAreaDTO();

        string good = "Good", notGood = "Not Good";

        #region Categories & Final Formula of L, W, H
        dbVastuArea.Categories = ["Aay", "Vyay", "Yoni", "Rksha", "Vaara", "Tithi", "Aysh"];

        int width = Converting(vastuAreaDTO.Width);
        int length = Converting(vastuAreaDTO.Length);
        int hight = Convert.ToInt32(Math.Ceiling(vastuAreaDTO.Height / 1.5));
        #endregion

        //New Length=ROUNDUP((C5-(2*C5/9))/1.5,0)
        //New Width =ROUNDUP((C6-(2*C6/9))/1.5,0)
        //New Height =C7/1.5

        double newLength = Math.Ceiling((length - (2.0 * length / 9.0)) / 1.5);
        double newWidth = Math.Ceiling((width - (2.0 * width / 9.0)) / 1.5);
        double newHight = Math.Ceiling(hight / 1.5);
        
        # region Remainder Values
        int aay = (int)newLength * 8 % 12;
        int vyay = (int)newWidth * 9 % 10;
        int yoni = (int)newWidth * 3 % 8;
        int home_Nakshatra = (int)newLength * 8 % 27;
        int rksha = 0;
        if (vastuAreaDTO.HomeOwner_Nakshatra > 0)
        {
            if (home_Nakshatra > vastuAreaDTO.HomeOwner_Nakshatra)
                rksha = (home_Nakshatra - vastuAreaDTO.HomeOwner_Nakshatra) + 1;
            else
                rksha = 28 - Math.Abs(home_Nakshatra - vastuAreaDTO.HomeOwner_Nakshatra);
        }
        else
        {
            rksha = home_Nakshatra;
        }
        int vaara = (int)newHight * 9 % 7;
        int tithi = (int)newHight * 9 % 30;
        int aysh = (int)newLength * width * 27 % 100;

        //int[] values = new int[] { aay, vyay, yoni, rksha, vaara, tithi, aysh };

        dbVastuArea.RemainderValues = [aay, vyay, yoni, rksha, vaara, tithi, aysh];
        #endregion

        #region Results 
        Dictionary<int, string> aayDic = new()
        {
            {1,"Poverty" },
            {2,"Spouse ill Health" },
            {3,"Fortune" },
            {4,"Victorious" },
            {5,"Pleasant Surprise" },
            {6,"Fruitful Desires" },
            {7,"Spiritually inclined" },
            {8,"Good Life" },
            {9,"Much Wealth" },
            {10,"Abundance of health" },
            {11,"Name & Fame" },
            {0,"Auspicious" },
        };

        Dictionary<int, string> vyayaDic = new()
        {
            {1,"Achieve Success" },
            {2,"Victorious" },
            {3,"Moderately happy" },
            {4,"Good things of life" },
            {5,"Victorious" },
            {6,"Defect of eyes" },
            {7,"Wealth" },
            {8,"Connected" },
            {9,"Good friends" },
            {0,"Abundance of health" },
        };

        Dictionary<int, string> yoniDic = new()
        {
            {1,"Dwhaja" },
            {2,"Dhuma" },
            {3,"Simha" },
            {4,"Shwana" },
            {5,"Vrshabha" },
            {6,"Khara" },
            {7,"Gaja" },
            {0,"Kaaka" },
        };

        Dictionary<int, string> vaaraDic = new()
        {
            {1,"Not Favourable" },
            {2,"Favourable" },
            {3,"Not Favourable" },
            {4,"Favourable" },
            {5,"Favourable" },
            {6,"Favourable" },
            {0,"Not Favourable" },
        };

        Dictionary<int, string> tithiDic = new()
        {
            {1,"Not Favourable" },
            {2,"Favourable" },
            {3,"Favourable" },
            {4,"Not Favourable" },
            {5,"Favourable" },
            {6,"Moderate" },
            {7,"Favourable" },
            {8,"Not Favourable" },
            {9,"Not Favourable" },
            {10,"Favourable" },
            {11,"Not Favourable" },
            {12,"Favourable" },
            {13,"Favourable" },
            {14,"Not Favourable" },
            {15,"Not Favourable" },
            {16,"Not Favourable" },
            {17,"Favourable" },
            {18,"Favourable" },
            {19,"Not Favourable" },
            {20,"Favourable" },
            {21,"Moderate" },
            {22,"Favourable" },
            {23,"Not Favourable" },
            {24,"Not Favourable" },
            {25,"Favourable" },
            {26,"Not Favourable" },
            {27,"Favourable" },
            {28,"Favourable" },
            {29,"Not Favourable" },
            {0,"Not Favourable" },
        };

        string aayResult = aayDic[aay];
        string vyayaResult = vyayaDic[vyay];
        string yoniResult = yoniDic[yoni];
        string vaaraResult = vaaraDic[vaara];
        string tithiResult = tithiDic[tithi];

        string rkshaResult;
        if (rksha == 1 || rksha == 3 || rksha == 5 || rksha == 7)
            rkshaResult = "Auspicious";
        else
            rkshaResult = "Not Auspicious";

        string ayshResult;
        if (aysh >= 50)
            ayshResult = good;
        else
            ayshResult = notGood;

        dbVastuArea.Results =
            [aayResult, vyayaResult, yoniResult, rkshaResult, vaaraResult, tithiResult, ayshResult];
        #endregion

        #region Remarks
        string aayVyayRemark;
        if (aay >= vyay)
            aayVyayRemark = good;
        else
            aayVyayRemark = notGood;

        string yoniRemark;
        if (yoni == 1 || yoni == 3 || yoni == 5 || yoni == 7)
            yoniRemark = good;
        else
            yoniRemark = notGood;

        string rkshaRemark;
        if (rksha == 1 || rksha == 3 || rksha == 5 || rksha == 7)
            rkshaRemark = good;
        else
            rkshaRemark = notGood;

        string vaaraRemark;
        if (vaaraResult == "Not Favourable")
            vaaraRemark = notGood;
        else
            vaaraRemark = good;

        string tithiRemark;
        if (tithiResult == "Not Favourable")
            tithiRemark = notGood;
        else
            tithiRemark = good;

        string ayshRemark;
        if (aysh >= 50)
            ayshRemark = good;
        else
            ayshRemark = notGood;


        dbVastuArea.Remarks =
            [aayVyayRemark, aayVyayRemark, yoniRemark, rkshaRemark, vaaraRemark, tithiRemark, ayshRemark];
        #endregion

        #region Final Result
        Dictionary<string, int> dict = new();

        foreach (var value in dbVastuArea.Remarks)
        {
            // When the key is not found, "count" will be initialized to 0
            dict.TryGetValue(value, out int count);
            dict[value] = count + 1;
        }

        if (dict[good] >= 4)
            dbVastuArea.FinalResult = good;
        else
            dbVastuArea.FinalResult = notGood;
        #endregion

        return dbVastuArea;
    }

    private int Converting(int input)
    {
        int part = input / 9;

        int paishacha = input - (part * 2);

        double hasta = Math.Ceiling(paishacha / 1.5);

        return Convert.ToInt32(hasta);
    }
    #endregion
}

