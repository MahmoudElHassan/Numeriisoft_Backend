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
        var dbModel = new PhoneNumber();

        var builder = new StringBuilder();
        List<string> list = new List<string>();
        int count = 0;

        foreach (var ch in phoneNumber)
        {
            builder.Append(ch);

            if ((++count % 1) == 0)
                builder.Append(',');
        }

        phoneNumber = builder.ToString();
        //Console.WriteLine("After Builder: {0}", str);
        string[] strArray = phoneNumber.Split(',');
        int iterations = strArray.Length - 1;

        for (int i = 0; i <= iterations; i++)
        {
            //Console.WriteLine(strArray[i]);
            string group = strArray[i] + (i < iterations ? strArray[i + 1] : "");

            if (group.Length == 2)
                list.Add(group);
        }

        dbModel.GroubNumber = list.ToArray();

        return await Task.FromResult(dbModel);
    }
    #endregion
}
