using System.Collections.Generic;
using ResourcesManagement;

public class ExtraProductionRule
{
    public ResourceType ResourceToGenerate;
    public Dictionary<ResourceType, int> InputCosts;
    public int Amount;
}