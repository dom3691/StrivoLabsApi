using StrivoLabsApi.Models.DTOs;

namespace StrivoLabsApi.Services
{
    public interface ISubscriptionService 
    {
        Task<SubscriptionResponse> SubscribeAsync(SubscriptionRequest request);
        Task<SubscriptionResponse> UnsubscribeAsync(SubscriptionRequest request);
        Task<StatusResponse> CheckStatusAsync(SubscriptionRequest request);
    }
}
