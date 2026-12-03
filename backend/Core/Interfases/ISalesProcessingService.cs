namespace Core.Interfases;

// Processes all pending sales atomically and returns how many were processed
public interface ISalesProcessingService
{
    Task<int> ProcessAllAsync();
}
