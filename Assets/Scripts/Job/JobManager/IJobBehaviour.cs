
using Scripts;

public interface IJobBehaviour
{
    void HandleJob(WorkerInstance worker);
    
    // Exemple dans un script qui implémente IJobBehaviour
    public void OnWorkerDeath(WorkerInstance worker)
    {
        if (worker.assignedBuilding != null)
        {
            worker.assignedBuilding.RemoveWorker(worker);
        }
        // Autres actions à faire lors de la mort du worker
    }
}