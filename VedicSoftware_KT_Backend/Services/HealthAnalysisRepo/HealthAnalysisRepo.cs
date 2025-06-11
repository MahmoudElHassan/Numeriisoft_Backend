using Microsoft.AspNetCore.Http.HttpResults;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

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
            DateTime lifePath = healthAnalysis.lifePath_Date;
            string total = "", str = "";
            int sum = 0, mainSum = 0;
            List<string> finalList = new() { "", "", "", "", "", "", "", "", "", };
            List<string> numberArray = new();
            List<string> numberArray2 = new();
            List<int> result = new();
            StringBuilder builder = new StringBuilder();

            string dateTimeString = healthAnalysis.birth_Date.Day.ToString() + lifePath.Day.ToString() + lifePath.Month.ToString() + lifePath.Year.ToString();

            int[] dateArray = dateTimeString
            .Where(char.IsDigit)
            .Select(c => int.Parse(c.ToString()))
            .ToArray();

            numberArray.Add(dateArray.ToString());

            // Sum the (Total = DD + MM + YYYY)
            total = lifePath.Day.ToString() + lifePath.Month.ToString() + lifePath.Year.ToString();

            builder = BuilderCycle(total);
            numberArray = new(builder.ToString().Split(','));
            sum = Sum(numberArray);

            // Loop till (Sum < 10) is true
            while (sum != mainSum)
            {
                mainSum = sum;
                builder = BuilderCycle(sum.ToString());
                numberArray2 = new(builder.ToString().Split(","));
                if (sum >= 10)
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
                if (x.Value != "" && x.Value != "0")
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
            dbModel.birthAndLifeBath_Number = healthAnalysis.birth_Date.Day.ToString() + sum.ToString();

            string birthDateAndLifeBathId = "BDNLPN" + dbModel.birthAndLifeBath_Number;
            dbModel.birthAndLifeBath_Content = GetNumberDescriptionsFromDB(birthDateAndLifeBathId);
            #endregion


            #region Validation the Names
            healthAnalysis.firstName = healthAnalysis.firstName.Trim().Replace(" ", "");
            healthAnalysis.middleName = healthAnalysis.middleName.Trim().Replace(" ", "");
            healthAnalysis.lastName = healthAnalysis.lastName.Trim().Replace(" ", "");

            if (!IsValidName(healthAnalysis.firstName) ||
                !IsValidName(healthAnalysis.middleName) ||
                !IsValidName(healthAnalysis.lastName))
                throw new ArgumentException("the names must be letters only!!");
            #endregion


            #region Health_Number
            int firstReq2 = 0, middleReq2 = 0, lastReq2 = 0, sumReq2 = 0;

            if (healthAnalysis.firstName != "")
                firstReq2 = ValueOfReqTwo(healthAnalysis.firstName.ToLower());

            if (healthAnalysis.middleName != "")
                middleReq2 = ValueOfReqTwo(healthAnalysis.middleName.ToLower());

            if (healthAnalysis.lastName != "")
                lastReq2 = ValueOfReqTwo(healthAnalysis.lastName.ToLower());

            sumReq2 = firstReq2 + middleReq2 + lastReq2;
            string healthId = "HNUM" + LessThan_22(sumReq2).ToString();

            dbModel.Health_Description = GetNumberDescriptionsFromDB(healthId);
            #endregion


            #region Pythagorean & Names Compound
            string namesletters = healthAnalysis.firstName + healthAnalysis.middleName + healthAnalysis.lastName;

            char[] charsArrayFirstName = healthAnalysis.firstName.Trim().ToLower().ToCharArray();
            char[] charsArrayAllNames = namesletters.Trim().ToLower().ToCharArray();

            string pythagoreanID = "HHIDN" + ValuePythagoreanID(charsArrayAllNames).ToString();
            dbModel.Pythagorean = GetNumberDescriptionsFromDB(pythagoreanID);

            // Names Compound
            string firstNamecompoundID = ValuesCompoundID(charsArrayFirstName).ToString();

            string allNamescompoundID = ValuesCompoundID(charsArrayAllNames).ToString();

            string firstNameForm = "As per your Name, First Name compound number is : ";
            string allNamesForm = "As per your Name, FULL Name compound number is : ";

            dbModel.Names_Compound = new()
            {
                FirstName = GetNumberCompoundFromDB(firstNamecompoundID, firstNameForm),
                AllNames = GetNumberCompoundFromDB(allNamescompoundID, allNamesForm),
            };

            //List<string> firstNameAlpha = new();
            //foreach (var alpha in charsArrayFirstName)
            //{
            //    firstNameAlpha.Add(alpha.ToString());
            //}

            //List<string> allNamesAlpha = new();
            //foreach (var alpha in charsArrayAllNames)
            //{
            //    allNamesAlpha.Add(alpha.ToString());
            //}
            #endregion


            #region Bith Date & Life Path Date

            if (healthAnalysis.lifePath_Date < healthAnalysis.birth_Date)
                throw new ArgumentException("Update date cannot be before birth date.");

            string bDay = healthAnalysis.birth_Date.Day.ToString();
            string bMonth = healthAnalysis.birth_Date.Month.ToString();
            string uYear = healthAnalysis.lifePath_Date.Year.ToString();
            string uMonth = healthAnalysis.lifePath_Date.Month.ToString();
            string uDay = healthAnalysis.lifePath_Date.Day.ToString();

            // Pad with leading zeros if necessary
            bDay = bDay.Length < 2 ? "0" + bDay : bDay;
            bMonth = bMonth.Length < 2 ? "0" + bMonth : bMonth;
            uMonth = uMonth.Length < 2 ? "0" + uMonth : uMonth;
            uDay = uDay.Length < 2 ? "0" + uDay : uDay;

            int tot = CalculateSum(bDay) + CalculateSum(bMonth) + CalculateSum(uYear);
            int totalResult = ReduceToSingleDigit(tot);

            int uMonthSum = totalResult + CalculateSum(uMonth);
            int uMonthResult = ReduceToSingleDigit(uMonthSum);

            int uDaySum = uMonthResult + CalculateSum(uDay);
            int uDayResult = ReduceToSingleDigit(uDaySum);

            // Implement the values to get the data from DB
            int PersonalYearNumber = totalResult;
            int PersonalMonthNumber = uMonthResult;
            int PersonalDayNumber = uDayResult;
            string PerYearContentId = GetContentId(totalResult, "PYN0");
            string PerMonContentId = GetContentId(uMonthResult, "PM0");
            string PerDayContentId = GetContentId(uDayResult, "PD0");
            string TDLIContentId = GetContentId(uDayResult, "TDLI0");
            string TDLAContentId = GetContentId(uDayResult, "TDLA0");


            dbModel.PersonalDayNumber = PersonalDayNumber;
            dbModel.PersonalMonthNumber = PersonalMonthNumber;
            dbModel.PersonalYearNumber = PersonalYearNumber;
            dbModel.PerDayContentId = GetDailyReportFromDB(PerDayContentId);
            dbModel.PerMonContentId = GetDailyReportFromDB(PerMonContentId);
            dbModel.PerYearContentId = GetDailyReportFromDB(PerYearContentId);
            dbModel.TDLIContentId = GetDailyReportFromDB(TDLIContentId);
            dbModel.TDLAContentId = GetDailyReportFromDB(TDLAContentId);

            #endregion


            #region Alphabet Content

            // Requirment 5
            //List<Content> resultArray = new();
            //List<char> charArray = GetUniqueChars(healthAnalysis.firstName, healthAnalysis.middleName, healthAnalysis.lastName);

            //foreach (var ch in charArray)
            //{
            //    string contentId = "ALPH" + ch.ToString().ToUpper();
            //    resultArray.Add(GetNumberDescriptionsFromDB(contentId));
            //}

            //dbModel.requirement_five = resultArray;

            // Alphabet Content
            string firstAlpha = healthAnalysis.firstName[0].ToString().ToUpper();
            string lastAlpha = healthAnalysis.firstName[healthAnalysis.firstName.Length - 1].ToString().ToUpper();
            string vowelAlpha = FindFirstRepeatedVowel(healthAnalysis.firstName).ToString().ToUpper();

            dbModel.Alphabet_Content = new()
            {
                FirstLetter = GetAlphabetContentFromDB(firstAlpha),
                LastLetter = GetAlphabetContentFromDB(lastAlpha),
                VowelLetter = GetAlphabetContentFromDB(vowelAlpha)
            };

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
                { "a", 1 }, { "b", 2 }, { "g", 3 }, { "d", 4 }, { "e", 5 }, { "v", 6 },
                { "u", 6 }, { "w", 6 }, { "z", 7 }, { "h", 8 }, { "th", 9 }, { "i", 10 },
                { "j", 10 }, { "y", 10 }, { "c", 11 }, { "k", 11 }, { "l", 12 }, { "m", 13 },
                { "n", 14 }, { "x", 15 }, { "o", 16 }, { "f", 17 }, { "p", 17 }, { "ts", 18 },
                { "tz", 18 }, { "q", 19 }, { "r", 20 }, { "s", 21 }, { "t", 22 },
            };

            for (int j = 0; j < charList.Count; j++)
            {
                if (charList[j] != " ")
                {
                    sum += kabalaValue[charList[j]];
                }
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

    int ValuePythagoreanID(char[] array)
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

    int ValuesCompoundID(char[] array)
    {
        try
        {
            List<string> values = new();
            Dictionary<int, int> dic = new Dictionary<int, int>();
            int result = 0;

            // Check the values
            // Waiting to check the values
            Dictionary<string, int> ChaldeanAlpha = new Dictionary<string, int>()
            {
                {"a", 1}, {"b", 2}, {"c", 3}, {"d", 4}, {"e", 5},
                {"u", 6}, {"o", 7}, {"f", 8}, {"i", 1}, {"k", 2},
                {"g", 3}, {"m", 4}, {"h", 5}, {"v", 6}, {"z", 7},
                {"p", 8}, {"j", 1}, {"r", 2}, {"l", 3}, {"t", 4},
                {"n", 5}, {"w", 6}, {"q", 1}, {"s", 3}, {"x", 5},
                {"y", 1}
            };
            for (int j = 0; j < array.ToList().Count; j++)
            {
                values.Add(ChaldeanAlpha[array.ToList()[j].ToString().ToLower()].ToString());
            }

            result = Sum(values);

            //dic = values.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            //// Find the most repeated number
            //if (dic.Any())
            //{
            //    var mostRepeated = dic.OrderByDescending(x => x.Value).First();
            //    result = mostRepeated.Key;
            //}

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
            int sum = 0;
            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }
            number = sum;
        }
        return number;
    }

    string GetContentId(int value, string prefix)
    {
        return value >= 1 && value <= 9 ? prefix + value : "";
    }

    Content GetDailyReportFromDB(string contentId)
    {
        var content = _context.Set<DAILYREPORT>().Where(c => c.ContentID.Contains(contentId)).First();

        Content result = new()
        {
            Description = content.Description,
            Title = content.Title,
        };

        return result;
    }

    Content GetNumberDescriptionsFromDB(string contentId)
    {
        var content = _context.Set<NumberDescriptions>().Where(c => c.ContentID.Contains(contentId)).First();

        Content result = new()
        {
            Description = content.Description,
            Title = content.Title,
        };

        return result;
    }

    AlphabetContent GetAlphabetContentFromDB(string alphabet)
    {
        string contentId = "ALPH" + alphabet.ToUpper();

        var content = _context.Set<NumberDescriptions>().Where(c => c.ContentID.Contains(contentId)).First();

        AlphabetContent result = new()
        {
            Alphabet = alphabet.ToUpper(),
            Description = content.Description,
            Title = content.Title,
        };

        return result;
    }

    NamesContent GetNumberCompoundFromDB(string compundId, string form)
    {
        string contentId = "CHLCOMP" + compundId;
        var content = _context.Set<NumberDescriptions>().Where(c => c.ContentID.Contains(contentId)).First();

        NamesContent result = new()
        {
            Value = form + compundId.ToUpper(),
            Description = content.Description,
        };

        return result;
    }

    static List<char> GetUniqueChars(string firstName, string middleName, string lastName)
    {
        string combined = firstName + middleName + lastName;
        List<char> uniqueChars = new List<char>();

        foreach (char c in combined)
        {
            if (!uniqueChars.Contains(c))
            {
                uniqueChars.Add(c);
            }
        }

        return uniqueChars;
    }

    static char? FindFirstRepeatedVowel(string input)
    {
        if (string.IsNullOrEmpty(input))
            return null;

        string vowels = "aeiouAEIOU";

        foreach (char c in input)
        {
            if (vowels.Contains(c))
            {
                return c; // Found the first vowel!
            }
        }

        return null;
    }

    static bool IsValidName(string input)
    {
        if (input == null) // Explicitly check for null
        {
            return false;
        }
        else if (input == "")
        {
            return true;
        }
        else
        {
            //input = input.Trim().Replace(" ", "");
            string pattern = @"^[a-zA-Z\s]+$"; // Letters and spaces only
            return Regex.IsMatch(input, pattern);
        }
    }

    #endregion

}
