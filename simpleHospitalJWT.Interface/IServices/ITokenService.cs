namespace simpleHospitalJWT.Interface.IServices
{
    public interface ITokenService
    {
        string TokenGenerator(string username, string role);
    }
}
