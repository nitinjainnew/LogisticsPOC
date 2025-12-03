using LogisticsPOC.Models;

namespace LogisticsPOC.Services
{
    public interface ILoadService
    {
        Task<IEnumerable<Load>> GetAllLoadsAsync();
        Task<Load?> GetLoadByIdAsync(int id);
        Task<Load> CreateLoadAsync(Load load);
        Task<Load> UpdateLoadAsync(Load load);
        Task<bool> DeleteLoadAsync(int id);
        Task<bool> LoadExistsAsync(int id);
    }
}
