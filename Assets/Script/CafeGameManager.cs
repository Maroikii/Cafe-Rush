using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CafeGameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text orderText;
    [SerializeField] private TMP_Text trayText;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private TMP_Text pointsText;

    private class Recipe
    {
        public string OrderMessage;
        public List<string> Ingredients;

        public Recipe(string orderMessage, List<string> ingredients)
        {
            OrderMessage = orderMessage;
            Ingredients = ingredients;
        }
    }

    private readonly List<Recipe> recipes = new List<Recipe>
    {
        new Recipe(
            "En svart kaffe, takk!",
            new List<string> { "Kaffe" }
        ),

        new Recipe(
            "En kaffe med melk, takk!",
            new List<string> { "Kaffe", "Melk" }
        ),

        new Recipe(
            "En kaffe med sukker, takk!",
            new List<string> { "Kaffe", "Sukker" }
        ),

        new Recipe(
            "En kaffe med melk og sukker, takk!",
            new List<string> { "Kaffe", "Melk", "Sukker" }
        ),

        new Recipe(
            "En te, takk!",
            new List<string> { "Te" }
        ),

        new Recipe(
            "En muffins, takk!",
            new List<string> { "Muffins" }
        ),

        new Recipe(
            "En Sandwich med ost, takk!",
            new List<string> { "Sandwich", "Ost" }
        ),

        new Recipe(
            "En Sandwich med skinke, takk!",
            new List<string> { "Sandwich", "Skinke" }
        ),

        new Recipe(
            "En Sandwich med ost og skinke, takk!",
            new List<string> { "Sandwich", "Ost", "Skinke" }
        ),

        new Recipe(
            "En kake, takk!",
            new List<string> { "Kake" }
        ),

        new Recipe(
            "En vaffel, takk!",
            new List<string> { "Vaffel" }
        ),

        new Recipe(
            "En vaffel med jordbærsyltetøy, takk!",
            new List<string> { "Vaffel", "Jordbærsyltetøy" }
        ),

        new Recipe(
            "En vaffel med bringebærsyltetøy, takk!",
            new List<string> { "Vaffel", "Bringebærsyltetøy" }
        )

    };

    private readonly List<string> selectedIngredients =
        new List<string>();

    private Recipe currentRecipe;
    private int currentRecipeIndex = -1;

    private void Start()
    {
        NewRandomOrder();
        UpdateTrayText();
    }

    public void AddIngredient(string ingredient)
    {
        selectedIngredients.Add(ingredient);

        feedbackText.text = ingredient + " ble lagt på brettet.";
        UpdateTrayText();
    }

    public void ClearTray()
    {
        selectedIngredients.Clear();

        feedbackText.text = "Brettet ble tømt.";
        UpdateTrayText();
    }

    public void ServeOrder()
    {
        bool correctOrder =
            selectedIngredients
                .OrderBy(ingredient => ingredient)
                .SequenceEqual(
                    currentRecipe.Ingredients
                        .OrderBy(ingredient => ingredient)
                );

        if (correctOrder)
        {
            feedbackText.text =
                "Perfekt! Kunden er fornøyd. Ny bestilling er klar.";

            selectedIngredients.Clear();
            UpdateTrayText();
            NewRandomOrder();
            points += 10;
            UpdatePointsText();
        }
        else
        {
            feedbackText.text =
                "Oi! Denne bestillingen stemmer ikke.";

            selectedIngredients.Clear();
            UpdateTrayText();
            points = Mathf.Max(0, points - 5);
            UpdatePointsText();
        }
    }

    private void NewRandomOrder()
    {
        int newRecipeIndex;

        do
        {
            newRecipeIndex = Random.Range(0, recipes.Count);
        }
        while (
            recipes.Count > 1 &&
            newRecipeIndex == currentRecipeIndex
        );

        currentRecipeIndex = newRecipeIndex;
        currentRecipe = recipes[currentRecipeIndex];

        orderText.text = currentRecipe.OrderMessage;
    }

    private void UpdateTrayText()
    {
        if (selectedIngredients.Count == 0)
        {
            trayText.text = "På brettet: Ingenting";
            return;
        }

        trayText.text =
            "På brettet: " + string.Join(", ", selectedIngredients);
    }

    private int points = 0;

    private void UpdatePointsText()
    {
        pointsText.text = "Poeng: " + points;
    }

    
}