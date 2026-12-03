namespace EduHub.Ch02.Abstractions;

/// <summary>Hợp đồng ghi log (DIP): service không biết log ra Console hay file.</summary>
public interface IAppLogger
{
    void Info(string message);
}
