// WordDisplay_TMP.cs
using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class WordDisplay_TMP : MonoBehaviour
{
    [Header("Textes des cartes (TextMeshPro)")]
    public TMP_Text card1Text;
    public TMP_Text card2Text;
    public TMP_Text card3Text;

    public GameObject card1;
    public GameObject card2;
    public GameObject card3;


    private List<string> words4 = new List<string>();
    private List<string> words6 = new List<string>();
    private List<string> words8 = new List<string>();

    void Start()
    {
        LoadWords();
        DisplayRandomWords();
    }

    void LoadWords()
    {
        words4 = LoadWordsFromFile("Words/mots4");
        words6 = LoadWordsFromFile("Words/mots6");
        words8 = LoadWordsFromFile("Words/mots8");
    }

    List<string> LoadWordsFromFile(string filePath)
    {
        TextAsset textFile = Resources.Load<TextAsset>(filePath);
        if (textFile == null)
        {
            Debug.LogError($"Fichier {filePath}.txt introuvable dans Resources !");
            return new List<string>();
        }

        return textFile.text
            .Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Trim().ToLower())
            .ToList();
    }

    // rendu public pour permettre de rafraîchir les mots depuis d'autres scripts
    public void DisplayRandomWords()
    {
        card1Text.text = GetRandomWord(words4);
        card2Text.text = GetRandomWord(words6);
        card3Text.text = GetRandomWord(words8);
    }

    string GetRandomWord(List<string> wordList)
    {
        if (wordList == null || wordList.Count == 0)
            return "----";
        int index = Random.Range(0, wordList.Count);
        return wordList[index];
    }
}
