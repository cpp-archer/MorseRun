using UnityEngine;
using TMPro;

public class WordChecker : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private UserChooseWord userChooseWord;   // script du choix du mot
    [SerializeField] private MorseInputDecoder morseDecoder;  // script du morse
    [SerializeField] private TMP_Text feedbackText;           // texte pour afficher les retours
    [SerializeField] private TMP_Text progressText;           // texte pour afficher la progression

    private string currentWord = "";
    private int currentIndex = 0;
    private bool isActive = false;

    // Pour stocker la dernière lettre décodée
    private char lastLetter = '\0';
    private bool hasNewLetter = false;

    void Start()
    {
        ResetChecker();
    }

    void Update()
    {
        // 1️⃣ Si aucun mot choisi, on attend
        if (!isActive)
        {
            string chosen = GetChosenWordSafe();
            if (!string.IsNullOrEmpty(chosen))
            {
                StartNewWord(chosen);
            }
            return;
        }

        // 2️⃣ On regarde si le morse a donné une nouvelle lettre
        if (hasNewLetter)
        {
            ProcessPlayerLetter(lastLetter);
            hasNewLetter = false;
        }
    }

    // ✉️ Méthode appelée par le MorseInputDecoder quand une lettre est décodée
    public void OnMorseLetterDecoded(char letter)
    {
        lastLetter = char.ToUpper(letter);
        hasNewLetter = true;
    }

    private string GetChosenWordSafe()
    {
        if (userChooseWord == null) return "";
        return userChooseWord.GetChosenWord(); // méthode qu’on va ajouter juste après
    }

    private void StartNewWord(string word)
    {
        currentWord = word.ToUpper().Trim();
        currentIndex = 0;
        isActive = true;
        UpdateProgress();
        if (feedbackText) feedbackText.text = "Tapez le mot en morse :";
        Debug.Log($"Mot choisi : {currentWord}");
    }

    private void ProcessPlayerLetter(char letter)
    {
        if (!char.IsLetter(letter)) return;

        char expected = currentWord[currentIndex];
        if (letter == expected)
        {
            currentIndex++;
            if (feedbackText) feedbackText.text = $"Correct : {letter}";
        }
        else
        {
            if (feedbackText) feedbackText.text = $"Faux : attendu {expected}, reçu {letter}";
            currentIndex = 0; // tu peux changer si tu veux pas reset
        }

        UpdateProgress();

        if (currentIndex >= currentWord.Length)
        {
            if (feedbackText) feedbackText.text = "✅ Mot réussi !";
            Debug.Log("Mot terminé !");
            ResetChecker();
        }
    }

    private void UpdateProgress()
    {
        if (progressText == null) return;

        string display = "";
        for (int i = 0; i < currentWord.Length; i++)
        {
            if (i < currentIndex) display += currentWord[i] + " ";
            else display += "_ ";
        }

        progressText.text = display.Trim();
    }

    private void ResetChecker()
    {
        currentWord = "";
        currentIndex = 0;
        isActive = false;
        if (progressText) progressText.text = "";
    }
}
