using Microsoft.EntityFrameworkCore;
using StrivoLabsApi.Data;
using StrivoLabsApi.Models.DTOs;
using StrivoLabsApi.Models.Entities;
using StrivoLabsApi.Models.Enums;

namespace StrivoLabsApi.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;

        public SubscriptionService(AppDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        public async Task<SubscriptionResponse> SubscribeAsync(SubscriptionRequest request)
        {
            // Validate token
            var token = await _tokenService.GetValidTokenAsync(request.ServiceId, request.TokenId);
            if (token == null)
            {
                return new SubscriptionResponse
                {
                    Success = false,
                    Message = "Invalid or expired token"
                };
            }

            // Check if already subscribed
            var existingSubscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.ServiceId == request.ServiceId && s.PhoneNumber == request.PhoneNumber);

            if (existingSubscriber != null)
            {
                if (existingSubscriber.Status == SubscriptionStatus.Subscribed)
                {
                    return new SubscriptionResponse
                    {
                        Success = false,
                        SubscriptionId = existingSubscriber.SubscriptionId,
                        Status = "subscribed",
                        Message = "User is already subscribed"
                    };
                }
                else
                {
                    // Resubscribe
                    existingSubscriber.Status = SubscriptionStatus.Subscribed;
                    existingSubscriber.SubscribedAt = DateTime.UtcNow;
                    existingSubscriber.UnsubscribedAt = null;

                    _context.Subscribers.Update(existingSubscriber);
                    await _context.SaveChangesAsync();

                    return new SubscriptionResponse
                    {
                        Success = true,
                        SubscriptionId = existingSubscriber.SubscriptionId,
                        Status = "subscribed",
                        Message = "User subscribed successfully"
                    };
                }
            }

            // Create new subscription
            var subscriber = new Subscriber
            {
                ServiceId = request.ServiceId,
                PhoneNumber = request.PhoneNumber,
                Status = SubscriptionStatus.Subscribed,
                SubscribedAt = DateTime.UtcNow
            };

            _context.Subscribers.Add(subscriber);
            await _context.SaveChangesAsync();

            return new SubscriptionResponse
            {
                Success = true,
                SubscriptionId = subscriber.SubscriptionId,
                Status = "subscribed",
                Message = "User subscribed successfully"
            };
        }

        public async Task<SubscriptionResponse> UnsubscribeAsync(SubscriptionRequest request)
        {
            // Validate token
            var token = await _tokenService.GetValidTokenAsync(request.ServiceId, request.TokenId);
            if (token == null)
            {
                return new SubscriptionResponse
                {
                    Success = false,
                    Message = "Invalid or expired token"
                };
            }

            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.ServiceId == request.ServiceId && s.PhoneNumber == request.PhoneNumber);


            if (subscriber == null)
            {
                return new SubscriptionResponse
                {
                    Success = false,
                    Message = "User is not subscribed"
                };
            }

            if (subscriber.Status == SubscriptionStatus.Unsubscribed)
            {
                return new SubscriptionResponse
                {
                    Success = false,
                    SubscriptionId = subscriber.SubscriptionId,
                    Status = "unsubscribed",
                    Message = "User is already unsubscribed"
                };
            }

            subscriber.Status = SubscriptionStatus.Unsubscribed;
            subscriber.UnsubscribedAt = DateTime.UtcNow;

            _context.Subscribers.Update(subscriber);
            await _context.SaveChangesAsync();

            return new SubscriptionResponse
            {
                Success = true,
                SubscriptionId = subscriber.SubscriptionId,
                Status = "unsubscribed",
                Message = "User unsubscribed successfully"
            };
        }

        public async Task<StatusResponse> CheckStatusAsync(SubscriptionRequest request)
        {
            // Validate token
            var token = await _tokenService.GetValidTokenAsync(request.ServiceId, request.TokenId);
            if (token == null)
            {
                return new StatusResponse
                {
                    Success = false,
                    PhoneNumber = request.PhoneNumber,
                    Message = "Invalid or expired token"
                };
            }

            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.ServiceId == request.ServiceId && s.PhoneNumber == request.PhoneNumber);

            if (subscriber == null)
            {
                return new StatusResponse
                {
                    Success = true,
                    PhoneNumber = request.PhoneNumber,
                    Status = "not_subscribed",
                    Message = "User is not subscribed"
                };
            }

            return new StatusResponse
            {
                Success = true,
                PhoneNumber = request.PhoneNumber,
                Status = subscriber.Status.ToString().ToLower(),
                SubscribedAt = subscriber.SubscribedAt,
                UnsubscribedAt = subscriber.UnsubscribedAt,
                Message = $"User is {subscriber.Status.ToString().ToLower()}"
            };
        }
    }
}
