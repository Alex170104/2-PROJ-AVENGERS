using System.Linq;
using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

namespace Worker
{
    public class WorkerJob : MonoBehaviour
    {
        private WorkerManager workerManager;
        private BuildingManager buildingManager;
        private Building building;
        
        public void AssignWorkersToBuilding(BuildingInstance buildingInstance, int requiredWorkers)
        {
            int assignedWorkers = 0;
            int existingAssigned = buildingInstance.assignedWorkers.Count;
            var availableWorkers = workerManager.workers.Where(w => w.assignedBuilding == null);

            foreach (var worker in availableWorkers)
            {
                // Assign the worker to the building
                worker.job = buildingInstance;
                worker.assignedBuilding = buildingInstance;
                worker.targetPosition = buildingInstance.position;
                worker.isOnPurpose = true;
                worker.stayDuration = 2f;

                // Role assignment based on building type
                if (building.Type == BuildingType.WoodCutter)
                {
                    bool assignAsCutter = (existingAssigned + assignedWorkers) % 2 == 0;
                    worker.isCutter = assignAsCutter;
                    worker.isTransporter = !assignAsCutter;

                    string role = assignAsCutter ? "Cutter" : "Transporter";
                    Debug.Log($"👷 Worker {worker.name} assigné comme {role} au bâtiment {building.Type}.");
                }
                else
                {
                    worker.isCutter = false;
                    worker.isTransporter = false;
                    Debug.Log($"👷 Worker {worker.name} assigné au bâtiment {building.Type} sans rôle spécifique.");
                }
                
                buildingInstance.assignedWorkers.Add(worker);
                assignedWorkers++;

                if (assignedWorkers >= requiredWorkers)
                    break;
            }

            if (assignedWorkers < requiredWorkers)
            {
                Debug.LogWarning($"❌ Pas assez de travailleurs disponibles. Assignés : {assignedWorkers} / {requiredWorkers}.");
            }
        }

        
        public void CheckAllWorkersJobs()
        {
            foreach (var worker in workerManager.workers)
            {
                if (worker.job != null)
                {
                    HandleWorkerJob(worker);
                }
                else
                {
                    Debug.Log($"Worker {worker.name} n'a pas de job assigné.");
                }
            }
        }
        
        public void HandleWorkerJob(WorkerInstance worker)
        {
            if (worker.job == null)
            {
                Debug.Log($"Worker {worker.name} n'a pas de job assigné.");
                return;
            }

            switch (worker.job.building.Type)
            {
                case BuildingType.WoodCutter:
                    HandleWoodcutterJob(worker);
                    break;
                case BuildingType.StoneQuarry:
                    HandleMinerJob(worker);
                    break;
                case BuildingType.FarmBerry:
                    HandleFarmerJob(worker);
                    break;
                default:
                    Debug.Log($"Job non reconnu pour le worker {worker.name} : {worker.job.building.Type}");
                    break;
            }
        }

        private void HandleWoodcutterJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Woodcutter.");
            if (worker.isTransporter)
            {
                Debug.Log($"Worker {worker.name} transporte le bois.");
                TransportWood(worker);
            }
            else if (worker.isCutter)
            {
                Debug.Log($"Worker {worker.name} coupe du bois.");
                // CutTrees(worker);
            }
        }

        private void TransportWood(WorkerInstance worker)
        {
            // Vérifier si le worker a un bâtiment assigné et s'il s'agit d'un WoodCutter
            if (worker.assignedBuilding != null && worker.assignedBuilding.building.Type == BuildingType.WoodCutter)
            {
                // Trouver l'inventory le plus proche
                var closestInventory = buildingManager.buildings
                    .Where(b => b.building.Type == BuildingType.Inventory)
                    .OrderBy(b => Vector3.Distance(worker.assignedBuilding.position, b.position))
                    .FirstOrDefault();

                if (closestInventory != null)
                {
                    Debug.Log($"Worker {worker.name} transporte le bois vers l'inventory {closestInventory.name}.");
                    worker.targetPosition = closestInventory.position; // Définir la position cible
                    DepositWood(worker, closestInventory); // Déposer le bois dans l'inventory
                }
                else
                {
                    Debug.LogWarning($"❌ Aucun inventory trouvé pour le worker {worker.name}.");
                }
            }
            else
            {
                Debug.Log($"Worker {worker.name} n'a pas de bâtiment assigné pour transporter le bois.");
            }
        }

        private void DepositWood(WorkerInstance worker, BuildingInstance closestInventory)
        {
            if (closestInventory != null)
            {
                // Vérifie si le worker transporte du bois
                if (worker.capacityResource > 0)
                {
                    // Ajoute le bois transporté par le worker à l'inventaire
                    closestInventory.inventoryStorageWOOD += worker.capacityResource;

                    Debug.Log($"✅ Worker {worker.name} a déposé {worker.capacityResource} bois dans l'inventory {closestInventory.name}.");

                    // Réinitialise la quantité de bois transportée par le worker
                    worker.capacityResource = 0;

                    // Met à jour l'état du worker
                    worker.isOnPurpose = false;
                }
                else
                {
                    Debug.LogWarning($"❌ Worker {worker.name} n'a pas de bois à déposer.");
                }
            }
            else
            {
                Debug.LogError($"❌ Aucun inventory valide pour déposer le bois.");
            }
        }
        
        // private void CutTrees(WorkerInstance worker, BuildingInstance woodCutter)
        // {
        //     Vector3Int woodCutterPos = woodCutter.position;
        //     int searchRadius = 3;
        //     
        //     
        // }
        
        
        
        
        
        private void HandleMinerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Miner.");
            // Logique spécifique au Miner
        }

        private void HandleFarmerJob(WorkerInstance worker)
        {
            Debug.Log($"Worker {worker.name} effectue le job de Farmer.");
            // Logique spécifique au Farmer
        }
    }
}