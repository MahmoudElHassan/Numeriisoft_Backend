using System.Text;

namespace VedicSoftware_KT_Backend;

public class PhoneNumberRepo : IPhoneNumberRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public PhoneNumberRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion

    #region Public Method
    public async Task<PhoneNumber> AddPhoneNumber(string phoneNumber)
    {
        try
        {
            var dbModel = new PhoneNumber();

            dbModel.PhoneNo = phoneNumber;

            // GroubNumber
            var builder = new StringBuilder();
            List<string> numberList = new List<string>();
            int count = 0;

            foreach (var ch in phoneNumber)
            {
                builder.Append(ch);

                if ((++count % 1) == 0)
                    builder.Append(',');
            }

            phoneNumber = builder.ToString();
            string[] strArray = phoneNumber.Split(',');
            int iterations = strArray.Length - 1;

            for (int i = 0; i <= iterations; i++)
            {
                string group = strArray[i] + (i < iterations ? strArray[i + 1] : "");

                if (group.Length == 2)
                    numberList.Add(group);
            }

            dbModel.GroubNumber = numberList.ToArray();

            // Impact & Results
            List<string> impactList = new List<string>();
            List<string> resultList = new List<string>();

            for (int i = 0; i < numberList.Count(); i++)
            {
                var dbNumbers = _context.Set<MobileTwoDigits>().Where(x => x.Number == numberList[i]).FirstOrDefault();

                if (dbNumbers != null)
                {
                    impactList.Add(dbNumbers.Impact);
                    resultList.Add(dbNumbers.Results);
                }
                else
                {
                    impactList.Add(null);
                    resultList.Add(null);
                }
            }

            dbModel.Impact = impactList.ToList();
            dbModel.Results = resultList.ToList();


            // SumNumber
            int sum = 0;
            for (int i = 0; i < strArray.Length; i++)
            {
                Int32.TryParse(strArray[i], out int num);
                sum += num;
            }
            dbModel.SumNumber = sum;


            // TotalNumber
            int total = 0;
            for (int i = 0; i < strArray.Length; i++)
            {
                if (strArray[i] != "0")
                    total++;
            }
            dbModel.TotalNumber = total;

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }

    public async Task<FivePhoneNumbersReturn> AddFivePhoneNumber(FivePhoneNumbers fivePhoneNumbers)
    {
        try
        {
            var dbModel = new FivePhoneNumbersReturn();

            dbModel.PhoneNo_One = AddPhoneNumber(fivePhoneNumbers.PhoneNo_One).Result;

            if (fivePhoneNumbers.PhoneNo_Two != "")
                dbModel.PhoneNo_Two = AddPhoneNumber(fivePhoneNumbers.PhoneNo_Two).Result;

            if (fivePhoneNumbers.PhoneNo_Three != "")
                dbModel.PhoneNo_Three = AddPhoneNumber(fivePhoneNumbers.PhoneNo_Three).Result;

            if (fivePhoneNumbers.PhoneNo_Four != "")
                dbModel.PhoneNo_Four = AddPhoneNumber(fivePhoneNumbers.PhoneNo_Four).Result;

            if (fivePhoneNumbers.PhoneNo_Five != "")
                dbModel.PhoneNo_Five = AddPhoneNumber(fivePhoneNumbers.PhoneNo_Five).Result;

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace);
        }
    }
    #endregion

}
