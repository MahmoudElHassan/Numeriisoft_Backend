namespace VedicSoftware_KT_Backend;

public interface IPhoneNumberRepo
{
    Task<PhoneNumber> AddPhoneNumber(string phoneNumber);
    Task<FivePhoneNumbersReturn> AddFivePhoneNumber(FivePhoneNumbers fivePhoneNumbers);
}
