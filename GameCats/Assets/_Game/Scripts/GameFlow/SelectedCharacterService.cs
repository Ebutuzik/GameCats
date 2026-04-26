// SelectedCharacterService.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectedCharacterService : MonoBehaviour
{
    private CharacterData selectedCharacter;

    public void SetSelectedCharacter(CharacterData character)
    {
        selectedCharacter = character;
    }

    public CharacterData GetSelectedCharacter()
    {
        return selectedCharacter;
    }
}