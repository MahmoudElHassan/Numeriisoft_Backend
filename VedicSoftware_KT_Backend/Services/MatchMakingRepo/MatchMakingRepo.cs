
using System.Text;
using System.Text.RegularExpressions;

namespace VedicSoftware_KT_Backend;

public class MatchMakingRepo : IMatchMakingRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public MatchMakingRepo(ApplicationDbContext context)
    {
        _context = context;

    }
    #endregion

    #region Public Methods

    public async Task<ReadMatchMaking> GetMatcMaking(AddMatchMaking matchMaking)
    {
        ReadMatchMaking dbModel = new();

        #region Validation the Names
        matchMaking.firstName_Boy = matchMaking.firstName_Boy.Trim().Replace(" ", "");
        matchMaking.firstName_Girl = matchMaking.firstName_Girl.Trim().Replace(" ", "");

        if (!IsValidName(matchMaking.firstName_Boy) ||
            !IsValidName(matchMaking.firstName_Girl))
            throw new ArgumentException("the names must be letters only!!");
        #endregion

        #region Requirment 2 => Health_Number
        int firstReqBoy = 0, firstReqGril = 0;

        if (matchMaking.firstName_Boy != "")
            firstReqBoy = ValueOfReqTwo(matchMaking.firstName_Boy.ToLower());
        
        if (matchMaking.firstName_Girl != "")
            firstReqGril = ValueOfReqTwo(matchMaking.firstName_Girl.ToLower());

        #endregion

        dbModel.Boy_Number = firstReqBoy;
        dbModel.Girl_Number = firstReqGril;

        return await Task.FromResult(dbModel);
    }
    #endregion


    #region Private Methods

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

    int ValueOfReqTwo(string name)
    {
        try
        {
            int sum = 0, result = 0;
            List<string> charList = new(ListOfReqTwo(name));

            // Waiting to check the values
            Dictionary<string, int> ChaldeanAlpha = new Dictionary<string, int>()
            {
                {"a", 1}, {"b", 2}, {"c", 3}, {"d", 4}, {"e", 5},
                {"u", 6}, {"o", 7}, {"f", 8}, {"i", 1}, {"k", 2},
                {"g", 3}, {"m", 4}, {"h", 5}, {"v", 6}, {"z", 7},
                {"p", 8}, {"j", 1}, {"r", 2}, {"l", 3}, {"t", 4},
                {"n", 5}, {"w", 6}, {"q", 1}, {"s", 2}, {"x", 3},
                {"y", 1}
            };

            for (int j = 0; j < charList.Count; j++)
            {
                if (charList[j] != " ")
                {
                    sum += ChaldeanAlpha[charList[j]];
                }
            }

            result = ReduceToSingleDigit(sum);

            return result;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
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
                charList.Add(strArray[i]);
            }

            return charList;
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }

    static int ReduceToSingleDigit(int number)
    {
        if (number < 0)
        {
            throw new ArgumentOutOfRangeException("Input number must be non-negative.");
        }

        while (number > 10)
        {
            int sum = 0;
            string numberStr = number.ToString(); // Convert to string to iterate through digits

            foreach (char digitChar in numberStr)
            {
                int digit = int.Parse(digitChar.ToString()); // Parse each digit back to int
                sum += digit;
            }
            number = sum; // Update the number with the sum of its digits
        }

        return number;
    }

    #endregion
}
