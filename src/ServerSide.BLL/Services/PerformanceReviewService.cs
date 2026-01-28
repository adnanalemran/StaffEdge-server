using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServerSide.BLL.Services
{
    public class PerformanceReviewService : IPerformanceReviewService
    {
        private readonly IPerformanceReviewRepository _reviewRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PerformanceReviewService(IPerformanceReviewRepository reviewRepository, IUnitOfWork unitOfWork)
        {
            _reviewRepository = reviewRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PerformanceReviewDto?> CreateAsync(CreatePerformanceReviewDto dto, int reviewerId, CancellationToken cancellationToken = default)
        {
            var review = new PerformanceReview
            {
                EmployeeId = dto.EmployeeId,
                ReviewerId = reviewerId,
                ReviewDate = dto.ReviewDate,
                ReviewPeriod = dto.ReviewPeriod.Trim(),
                Strengths = dto.Strengths?.Trim(),
                AreasForImprovement = dto.AreasForImprovement?.Trim(),
                Goals = dto.Goals?.Trim(),
                Comments = dto.Comments?.Trim(),
                OverallRating = dto.OverallRating,
                Status = ReviewStatus.Completed,
                CreatedAt = DateTime.UtcNow
            };

            await _reviewRepository.Create(review);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(review.Id, cancellationToken);
        }

        public async Task<PerformanceReviewDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetAll(r => r.Id == id, null);
            var review = reviews.FirstOrDefault();
            return review == null ? null : MapToDto(review);
        }

        public async Task<List<PerformanceReviewDto>> GetByEmployeeAsync(int employeeId, CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetByEmployeeAsync(employeeId, cancellationToken);
            return reviews.Select(MapToDto).ToList();
        }

        public async Task<List<PerformanceReviewDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetAll(null, null);
            return reviews.Select(MapToDto).ToList();
        }

        public async Task<bool> UpdateAsync(int id, CreatePerformanceReviewDto dto, CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetAll(r => r.Id == id, null);
            var review = reviews.FirstOrDefault();
            if (review == null) return false;

            review.ReviewDate = dto.ReviewDate;
            review.ReviewPeriod = dto.ReviewPeriod.Trim();
            review.Strengths = dto.Strengths?.Trim();
            review.AreasForImprovement = dto.AreasForImprovement?.Trim();
            review.Goals = dto.Goals?.Trim();
            review.Comments = dto.Comments?.Trim();
            review.OverallRating = dto.OverallRating;
            review.UpdatedAt = DateTime.UtcNow;

            await _reviewRepository.Update(review, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetAll(r => r.Id == id, null);
            var review = reviews.FirstOrDefault();
            if (review == null) return false;

            await _reviewRepository.Remove(review);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> AcknowledgeAsync(int id, int employeeId, CancellationToken cancellationToken = default)
        {
            var reviews = await _reviewRepository.GetAll(r => r.Id == id && r.EmployeeId == employeeId, null);
            var review = reviews.FirstOrDefault();
            if (review == null) return false;

            review.Status = ReviewStatus.Acknowledged;
            review.UpdatedAt = DateTime.UtcNow;

            await _reviewRepository.Update(review, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static PerformanceReviewDto MapToDto(PerformanceReview review)
        {
            return new PerformanceReviewDto
            {
                Id = review.Id,
                EmployeeId = review.EmployeeId,
                EmployeeName = review.Employee?.Name,
                ReviewerId = review.ReviewerId,
                ReviewerName = review.Reviewer?.Name,
                ReviewDate = review.ReviewDate,
                ReviewPeriod = review.ReviewPeriod,
                Strengths = review.Strengths,
                AreasForImprovement = review.AreasForImprovement,
                Goals = review.Goals,
                Comments = review.Comments,
                OverallRating = review.OverallRating,
                Status = (int)review.Status,
                StatusName = review.Status.ToString(),
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
        }
    }
}
