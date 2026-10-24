// Este script cria uma lista de tipos possíveis de essência.
// Ele NÃO precisa de "using UnityEngine" porque não usa nada da Unity diretamente.

// "enum" é uma lista fixa de opções.
// Vamos usar isso para dizer qual tipo de essência cada objeto representa.
public enum EssenceType
{
    // Essência que aumenta a velocidade do player
    Speed,

    // Essência que aumenta o dano do player
    Strength,

    // Essência que recupera a vida do player
    Health
}