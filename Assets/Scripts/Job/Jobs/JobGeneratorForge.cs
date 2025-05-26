using System.Collections.Generic;
using Job.JobManager;
using ResourcesManagement;

public class JobGeneratorForge : BaseJobForgeBehaviour
{
    protected override float GenerationInterval => 1f; // 1 min
    protected override int GenerationAmount => 1; // 1 ressource par intervalle
}
