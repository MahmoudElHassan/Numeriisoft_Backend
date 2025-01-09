using Microsoft.AspNetCore.Http.HttpResults;
using System.Text;

namespace VedicSoftware_KT_Backend;

public class HealthAnalysisRepo : IHealthAnalysisRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public HealthAnalysisRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion


    #region Public Methods
    public async Task<ReadHealthAnalysis> Name_HealthAnalysis(HealthAnalysisDTO healthAnalysis)
    {
        try
        {
            ReadHealthAnalysis dbModel = new();


            #region Requirment 1
            // Variables
            DateTime datetime = healthAnalysis.birthDate;
            string total = "", str = "";
            int sum = 0, mainSum = 0;
            List<string> finalList = new() { "", "", "", "", "", "", "", "", "", };
            List<string> numberArray = new();
            List<string> numberArray2 = new();
            List<int> result = new();
            StringBuilder builder = new StringBuilder();

            string dateTimeString = datetime.Day.ToString() + datetime.Month.ToString() + datetime.Year.ToString();

            int[] dateArray = dateTimeString
            .Where(char.IsDigit)
            .Select(c => int.Parse(c.ToString()))
            .ToArray();

            numberArray.Add(dateArray.ToString());

            // Sum the (Total = DD + MM + YYYY)
            total = datetime.Day.ToString() + datetime.Month.ToString() + datetime.Year.ToString();

            builder = BuilderCycle(total);
            numberArray = new(builder.ToString().Split(','));
            sum = Sum(numberArray);

            // Loop till (Sum < 10) is true
            while (sum != mainSum)
            {
                mainSum = sum;
                builder = BuilderCycle(sum.ToString());
                numberArray2 = new(builder.ToString().Split(","));
                if (sum > 10)
                {
                    for (int j = 0; j < numberArray2.Count; j++)
                    {
                        numberArray.Add(numberArray2[j]);
                    }
                }
                else
                {
                    numberArray.Add(sum.ToString());
                }
                sum = Sum(numberArray2);
            }

            // Get the repeated Values togeter
            var q = from x in numberArray
                    group x by x into g
                    let count = g.Count()
                    orderby count descending
                    select new { Value = g.Key, Count = count };

            foreach (var x in q)
            {
                if (x.Value != "")
                {
                    for (int i = 0; i < x.Count; i++)
                    {
                        str += x.Value;
                    }
                    Int32.TryParse(x.Value, out int num);
                    int index = num - 1;
                    finalList.RemoveAt(index);
                    finalList.Insert(index, str);
                    str = "";
                }
            }

            // Convert list from String to Int and Return
            foreach (var item in finalList)
            {
                Int32.TryParse(item, out int num);
                result.Add(num);
            }

            dbModel.requirement_one = result;

            #endregion


            #region Validation the Names
            if (!healthAnalysis.firstName.All(char.IsLetter) ||
                !healthAnalysis.middleName.All(char.IsLetter) ||
                !healthAnalysis.lastName.All(char.IsLetter))
                throw new ArgumentException("the names must be letters only!!");
            #endregion


            #region Requirment 2 => Health_Number
            int firstReq2 = 0, middleReq2 = 0, lastReq2 = 0, sumReq2 = 0;

            if (healthAnalysis.firstName != "")
                firstReq2 = ValueOfReqTwo(healthAnalysis.firstName.ToLower());

            if (healthAnalysis.middleName != "")
                middleReq2 = ValueOfReqTwo(healthAnalysis.middleName.ToLower());

            if (healthAnalysis.lastName != "")
                lastReq2 = ValueOfReqTwo(healthAnalysis.lastName.ToLower());

            sumReq2 = firstReq2 + middleReq2 + lastReq2;

            dbModel.Health_Number = LessThan_22(sumReq2);
            #endregion


            #region Requirment 3 => Pythagorean
            string letters = healthAnalysis.firstName + healthAnalysis.middleName + healthAnalysis.lastName;
            char[] charsArray = letters.ToLower().ToCharArray();
            dbModel.Pythagorean = ValueOfReqThree(charsArray);
            #endregion


            #region Requirment 4 => 
            if (healthAnalysis.updateDate < healthAnalysis.birthDate)
            {
                throw new ArgumentException("Update date cannot be before birth date.");
            }

            string bDate = healthAnalysis.birthDate.Day.ToString();
            string bMonth = healthAnalysis.birthDate.Month.ToString();
            string uYear = healthAnalysis.updateDate.Year.ToString();
            string uMonth = healthAnalysis.updateDate.Month.ToString();
            string uDate = healthAnalysis.updateDate.Day.ToString();

            // Pad with leading zeros if necessary
            bDate = bDate.Length < 2 ? "0" + bDate : bDate;
            bMonth = bMonth.Length < 2 ? "0" + bMonth : bMonth;
            uMonth = uMonth.Length < 2 ? "0" + uMonth : uMonth;
            uDate = uDate.Length < 2 ? "0" + uDate : uDate;

            int tot = CalculateSum(bDate) + CalculateSum(bMonth) + CalculateSum(uYear);
            int tot1 = ReduceToSingleDigit(tot);
            int tot2 = ReduceToSingleDigit(tot1);

            int pMon1 = tot2 + CalculateSum(uMonth);
            int pMon2 = ReduceToSingleDigit(pMon1);

            int pDate1 = pMon2 + CalculateSum(uDate);
            int pDate2 = ReduceToSingleDigit(pDate1);
            int pDate3 = ReduceToSingleDigit(pDate2);

            // Implement the values to get the data from DB
            int PersonalYearNumber = tot2;
            int PersonalMonthNumber = pMon2;
            int PersonalDateNumber = pDate3;
            string PerYearContentId = GetContentId(tot2, "PYN");
            string PerMonContentId = GetContentId(pMon2, "PM0");
            string PerDayContentId = GetContentId(pDate3, "PD0");
            string TDLIContentId = GetContentId(pDate3, "TDLI0");
            string TDLAContentId = GetContentId(pDate3, "TDLA0");


            #endregion


            #region Requirment 5 => 

            #endregion

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }

    }

    #endregion


    #region Privte Methods
    StringBuilder BuilderCycle(string dateStr1)
    {
        StringBuilder builder = new();

        int count = 0;

        foreach (var ch in dateStr1)
        {
            builder.Append(ch);

            if ((++count % 1) == 0)
                builder.Append(',');
        }

        return builder;
    }

    int Sum(List<string> numberArray)
    {
        int sum = 0;
        for (int i = 0; i < numberArray.Count; i++)
        {
            Int32.TryParse(numberArray[i], out int num);
            sum += num;
        }

        return sum;
    }


    List<string> ListOfReqTwo(string name)
    {
        try
        {
            StringBuilder builderSecond = new();
            int count = 0;
            List<string> charList = new();

            foreach (var ch in name)
            {
                builderSecond.Append(ch);

                if ((++count % 1) == 0)
                    builderSecond.Append(',');
            }

            List<string> strArray = new(builderSecond.ToString().Split(','));

            for (int i = 0; i < strArray.Count - 1; i++)
            {
                if (strArray[i] == "t")
                {
                    if (strArray[i + 1] == "s" ||
                        strArray[i + 1] == "z" ||
                        strArray[i + 1] == "h")
                    {
                        string group = strArray[i] + (i < strArray.Count - 1 ? strArray[i + 1] : "");

                        charList.Add(group);
                        strArray.Remove(strArray[i + 1]);
                        strArray.Remove(strArray[strArray.Count - 1]);
                    }
                    else
                    {
                        charList.Add(strArray[i]);
                    }
                }
                else
                {
                    charList.Add(strArray[i]);
                }
            }

            return charList;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }

    int ValueOfReqTwo(string name)
    {
        try
        {
            int sum = 0, result = 0;
            List<string> charList = new(ListOfReqTwo(name));

            // Waiting to check the values
            Dictionary<string, int> kabalaValue = new()
        {
            { "a", 1 },
            { "b", 2 },
            { "g", 3 },
            { "d", 4 },
            { "e", 5 },
            { "v", 6 },
            { "u", 6 },
            { "w", 6 },
            { "z", 7 },
            { "h", 8 },
            { "th", 9 },
            { "i", 10 },
            { "j", 10 },
            { "y", 10 },
            { "c", 11 },
            { "k", 11 },
            { "l", 12 },
            { "m", 13 },
            { "n", 14 },
            { "x", 15 },
            { "o", 16 },
            { "f", 17 },
            { "p", 17 },
            { "ts", 18 },
            { "tz", 18 },
            { "q", 19 },
            { "r", 20 },
            { "s", 21 },
            { "t", 22 },
        };

            for (int j = 0; j < charList.Count; j++)
            {
                sum += kabalaValue[charList[j]];
            }

            result = LessThan_22(sum);

            return result;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }

    int LessThan_22(int sum)
    {
        try
        {
            int result = 0;

            if (sum > 22)
            {
                while (sum != 0)
                {
                    result += sum % 10;
                    sum /= 10;
                }
            }
            else
            {
                result = sum;
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }


    int ValueOfReqThree(char[] array)
    {
        try
        {
            List<int> values = new();
            Dictionary<int, int> dic = new Dictionary<int, int>();
            int result = 0;

            // Check the values
            Dictionary<string, int> kabalaValue = new()
        {
            { "a", 1 },
            { "b", 2 },
            { "c", 3 },
            { "d", 4 },
            { "e", 5 },
            { "f", 6 },
            { "g", 7 },
            { "h", 8 },
            { "i", 9 },
            { "j", 1 },
            { "k", 2 },
            { "l", 3 },
            { "m", 4 },
            { "n", 5 },
            { "o", 6 },
            { "p", 7 },
            { "q", 8 },
            { "r", 9 },
            { "s", 1 },
            { "t", 2 },
            { "u", 3 },
            { "v", 4 },
            { "w", 5 },
            { "x", 6 },
            { "y", 7 },
            { "z", 8 },
        };

            for (int j = 0; j < array.ToList().Count; j++)
            {
                values.Add(kabalaValue[array.ToList()[j].ToString()]);
            }

            dic = values.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            // Find the most repeated number
            if (dic.Any())
            {
                var mostRepeated = dic.OrderByDescending(x => x.Value).First();
                result = mostRepeated.Key;
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }


    int CalculateSum(string numberStr)
    {
        int sum = 0;
        foreach (char c in numberStr)
        {
            if (char.IsDigit(c)) // Check if it's a digit to avoid possible exceptions
            {
                sum += int.Parse(c.ToString());
            }
        }
        return sum;
    }

    int ReduceToSingleDigit(int number)
    {
        while (number > 9)
        {
            number = CalculateSum(number.ToString());
        }
        return number;
    }

    string GetContentId(int value, string prefix)
    {
        return value >= 1 && value <= 9 ? prefix + value : "";
    }


    #endregion

}
