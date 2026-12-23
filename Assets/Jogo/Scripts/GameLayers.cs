// Camadas usadas pela física. O montador dá nome a elas em
// Edit > Project Settings > Tags and Layers.
public static class GameLayers
{
    public const int Breakable = 8;   // objetos que o jogador quebra
    public const int Debris = 9;      // cacos soltos pelo chão
    public const int Player = 10;

    // O que segura o golpe: paredes (camada 0) e objetos quebráveis
    public const int HittableMask = (1 << 0) | (1 << Breakable);
}
