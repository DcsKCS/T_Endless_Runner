using UnityEngine;

[CreateAssetMenu(
    fileName = "CoinData",
    menuName = "Game/Coin Data"
)]
public class CoinData : ScriptableObject
{
    [Header("Coin")]
    public int value = 1;

    [Header("Animation")]
    public RuntimeAnimatorController animator;

    [Header("Audio")]
    public AudioClip collectSFX;
}