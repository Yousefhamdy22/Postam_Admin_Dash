using Admin_Dash.Models;
using Application.Features.Packages.Common.Dto;
using Domian.Entities.Packages;
using Application.Features.Packages.Command.RecivePackages;

namespace Admin_Dash.Services.Abstraction
{
    public interface IPackageService
    {
       
        Task<ApiResult<IEnumerable<PackageDto>>> GetPacakges();
        Task<ApiResult<PackageDto>> GetPAcakgeWithTrackingNumber(string trackingNumber);
        Task<Dictionary<PackageStatus, int>> GetStatusCountsAsync();
        Task<bool> DeletePackageAsync(Guid id);

        // New overload that accepts the command that backend expects
        Task<ApiResult<PackageDto>> ReceivePackageAsync(ReceivePackageCommand command);
    }
}
