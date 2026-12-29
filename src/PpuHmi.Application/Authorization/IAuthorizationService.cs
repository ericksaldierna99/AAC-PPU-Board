namespace PpuHmi.Application.Authorization;

public interface IAuthorizationService
{
    bool HasProcessChangePermission();
}
