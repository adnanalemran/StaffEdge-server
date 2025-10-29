using StaffEdge.DAL.Domain;
using StaffEdge.DAL.Interface;
using StaffEdge.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaffEdge.BLL.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly DAL.Interface.IUnitOfWork _unitOfWork;


        public UserService(IUserRepository userRepository, DAL.Interface.IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<User>> GetUsers() => await _userRepository.GetAllAsync();

        public async Task<BLL.DTO.PagedResult<User>> GetUsersPaged(int page = 1, int pageSize = 20)
        {
            var (items, total) = await _userRepository.GetPagedAsync(page, pageSize);
            return new BLL.DTO.PagedResult<User>
            {
                Items = items,
                Total = total,
                Page = page,
                PageSize = pageSize
            };
        }


        public async Task<User?> GetUserById(int id) => await _userRepository.GetByIdAsync(id);


        public async Task<User?> GetUserByEmail(string email) => await _userRepository.GetByEmailAsync(email);


        public async Task<bool> CreateUser(User user)
        {
            var existing = await _userRepository.GetByEmailAsync(user.Email!);
            if (existing != null) return false;
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            // Hash password before saving (hashing logic should be elsewhere ideally)
            // user.PasswordHash = HashHelper.Hash(user.Password);


            await _userRepository.AddAsync(user);
            return await _unitOfWork.SaveChangesAsync();
        }


        public async Task<bool> UpdateUser(User user)
        {
            await _userRepository.UpdateAsync(user);
            return await _unitOfWork.SaveChangesAsync();
        }


        public async Task<bool> DeleteUser(int id)
        {
            await _userRepository.DeleteAsync(id);
            return await _unitOfWork.SaveChangesAsync();
        }
    }
}
