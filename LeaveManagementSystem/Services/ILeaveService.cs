using LeaveManagementSystem.Models;
using LeaveManagementSystem.Models.DTOs;

namespace LeaveManagementSystem.Services
{
    public interface ILeaveService
    {
        // Employee ke liye methods
        
        Task<(bool success, string message)> ApplyLeaveAsync(int userId, LeaveRequestDto request);
        Task<List<LeaveResponseDto>> GetMyLeavesAsync(int userId);
        Task<(int total, int used, int remaining)> GetLeaveBalanceAsync(int userId);

        // Admin/Manager ke liye methods
        Task<List<LeaveResponseDto>> GetPendingLeavesAsync();
        Task<bool> ApproveLeaveAsync(int leaveId, int managerId, string remarks);
        Task<bool> RejectLeaveAsync(int leaveId, int managerId, string remarks);


    }
}