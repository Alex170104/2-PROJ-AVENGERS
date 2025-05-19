using Scripts;
using UnityEngine;

public class JobMarketPlace : MonoBehaviour, IJobBehaviour
{
    private MarketImporterBehaviour importer;
    // private MarketExporterBehaviour exporter;

    private void Start()
    {
        importer = GetComponent<MarketImporterBehaviour>();
        // exporter = GetComponent<MarketExporterBehaviour>();
    }

    public void HandleJob(WorkerInstance worker)
    {
        // Par exemple : slots 0 et 1 = importer, slots 2 et 3 = exporter
        int index = worker.assignedBuilding.assignedWorkers.IndexOf(worker);

        if (index < 2)
        {
            importer.HandleJob(worker);
        }
        // else
        // {
        //     exporter.HandleJob(worker);
        // }
    }
}