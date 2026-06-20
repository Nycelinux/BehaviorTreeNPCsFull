using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConvaiContextProvider : MonoBehaviour
{
    private NPC_Villager villager;
    private NPC_Memory memory;
    private NPCReaction reaction;
    private RelationshipData relationshipData;

    void Awake()
    {
        villager = GetComponent<NPC_Villager>();
        memory = GetComponent<NPC_Memory>();
        reaction = GetComponent<NPCReaction>();
        relationshipData = GetComponent<RelationshipData>();
    }

    public string BuildContext()
    {
        string context = "";
        if(villager != null)
        {
            context += "Name: " + villager.npcName + "\n";
            context += "Problem: Let the character describe a personal problem in a unique way each time.\n";
        }
        if (memory != null)
        {
            context += "Memories: \n";
            context += memory.GetMemoryText();
        }
        if (reaction != null)
        {
            context += "Hunger: " + reaction.hunger + "\n";
            context += "Faith: " + reaction.faith + "\n";
            context += "Fear: " + reaction.fear + "\n";
            context += "Loyality: " + reaction.loyality + "\n";
        }
        if (relationshipData != null)
        {
            context += "relationship state: "+ relationshipData.GetRelationShipSummary() + "\n";
            context += "Respect: "+ relationshipData.respect + "\n";
            context += "Trust: "+ relationshipData.trust + "\n";
            context += "Fear of Player: "+ relationshipData.fearOfPlayer + "\n";
            context += "Friendship: "+ relationshipData.friendship + "\n";
        }
        return context;
    }

    public string BuildConvaiPrompt()
    {
        string prompt = BuildContext();

        prompt += "\nYou are Ix Chel, a villager living in a small Mayan settlement.";
        prompt += "\nGenerate a unique personal problem based on your current life situation.";
        prompt += "\nDo not reuse the same problem twice.";
        prompt += "\nKeep responses under 2 sentences.";
        prompt += "\nStay in character at all times.";

        return prompt;
    }
}

