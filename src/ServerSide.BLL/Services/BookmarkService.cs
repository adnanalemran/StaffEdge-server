using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using ServerSide.BLL.DTO;
using ServerSide.BLL.Interface;
using ServerSide.DAL.Domain;
using ServerSide.DAL.Interface;

namespace ServerSide.BLL.Services
{
    public class BookmarkService : BaseService<Bookmark>, IBookmarkService
    {
        private readonly IBookmarkRepository _bookmarkRepository;

        public BookmarkService(IBookmarkRepository bookmarkRepository, IUnitOfWork unitOfWork)
            : base(bookmarkRepository, unitOfWork)
        {
            _bookmarkRepository = bookmarkRepository;
        }

        protected override Expression<Func<Bookmark, bool>> GetIdFilterExpression(int id)
            => b => b.Id == id;

        public async Task<IEnumerable<BookmarkDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var bookmarks = await _bookmarkRepository.GetAllAsync(cancellationToken);
            return bookmarks.Select(MapToDto);
        }

        public async Task<IEnumerable<BookmarkDto>> GetByUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            var bookmarks = await _bookmarkRepository.GetByUserAsync(userId, cancellationToken);
            return bookmarks.Select(MapToDto);
        }

        public async Task<BookmarkDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _bookmarkRepository.GetByIdAsync(id, cancellationToken);
            return entity == null ? null : MapToDto(entity);
        }

        public async Task<bool> CreateAsync(BookmarkDto bookmarkDto, CancellationToken cancellationToken = default)
        {
            var entity = new Bookmark
            {
                Title = bookmarkDto.Title.Trim(),
                Url = bookmarkDto.Url.Trim(),
                Description = string.IsNullOrWhiteSpace(bookmarkDto.Description) ? null : bookmarkDto.Description.Trim(),
                Icon = string.IsNullOrWhiteSpace(bookmarkDto.Icon) ? null : bookmarkDto.Icon.Trim(),
                Category = string.IsNullOrWhiteSpace(bookmarkDto.Category) ? null : bookmarkDto.Category.Trim(),
                Order = bookmarkDto.Order,
                UserId = bookmarkDto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            await _bookmarkRepository.AddAsync(entity, cancellationToken);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (saved)
            {
                bookmarkDto.Id = entity.Id;
                bookmarkDto.CreatedAt = entity.CreatedAt;
            }

            return saved;
        }

        public async Task<bool> UpdateAsync(int id, BookmarkDto bookmarkDto, CancellationToken cancellationToken = default)
        {
            var entity = await _bookmarkRepository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return false;

            entity.Title = bookmarkDto.Title.Trim();
            entity.Url = bookmarkDto.Url.Trim();
            entity.Description = string.IsNullOrWhiteSpace(bookmarkDto.Description) ? null : bookmarkDto.Description.Trim();
            entity.Icon = string.IsNullOrWhiteSpace(bookmarkDto.Icon) ? null : bookmarkDto.Icon.Trim();
            entity.Category = string.IsNullOrWhiteSpace(bookmarkDto.Category) ? null : bookmarkDto.Category.Trim();
            entity.Order = bookmarkDto.Order;
            entity.UpdatedAt = DateTime.UtcNow;

            await _bookmarkRepository.UpdateAsync(entity, cancellationToken);
            var saved = await UnitOfWork.SaveChangesAsync(cancellationToken);

            if (saved)
            {
                bookmarkDto.UpdatedAt = entity.UpdatedAt;
            }

            return saved;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _bookmarkRepository.DeleteAsync(id, cancellationToken);
            return await UnitOfWork.SaveChangesAsync(cancellationToken);
        }

        private static BookmarkDto MapToDto(Bookmark entity)
        {
            return new BookmarkDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Url = entity.Url,
                Description = entity.Description,
                Icon = entity.Icon,
                Category = entity.Category,
                Order = entity.Order,
                UserId = entity.UserId,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}
