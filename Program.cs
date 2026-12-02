//Programme : Character Inventory
//Creator : Mia Lassine 107B
//Date : 02/12/2026


namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = {"Diamond Sword", "Diamond Pickaxe", "Golden Apple", "Oak Plank"};
        int[] itemQuantities = {1, 1, 24, 64};
        int[] itemValues = {100, 100, 10, 2};

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine("----------------------------------------------------------------------");
            Console.Write("[" + (i + 1).ToString() + "]" + " - " + itemQuantities[i] + " " +  itemNames[i]);
            Console.WriteLine(" : " + itemValues[i] * itemQuantities[i] + " pièces d'or");
        }


    }
}