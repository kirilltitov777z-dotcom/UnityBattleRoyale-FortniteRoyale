using System;
using UnityEngine;

namespace UnityPUBG.Scripts.Fortnite
{
    /// <summary>
    /// ЭКО-коины. Валюта за место в катке. Хранится в PlayerPrefs, чтобы не слетала между запусками.
    /// </summary>
    public class EcoWallet : MonoBehaviour
    {
        public const string CurrencyName = "ЭКО";

        private const string BalanceKey = "FortniteUpgrade.EcoBalance";
        private const string MatchesKey = "FortniteUpgrade.MatchesPlayed";
        private const string WinsKey = "FortniteUpgrade.Wins";

        public static EcoWallet Instance { get; private set; }

        public int Balance { get; private set; }
        public int MatchesPlayed { get; private set; }
        public int Wins { get; private set; }

        public event Action<int> OnBalanceChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Balance = PlayerPrefs.GetInt(BalanceKey, 0);
            MatchesPlayed = PlayerPrefs.GetInt(MatchesKey, 0);
            Wins = PlayerPrefs.GetInt(WinsKey, 0);
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Balance += amount;
            PlayerPrefs.SetInt(BalanceKey, Balance);
            PlayerPrefs.Save();

            if (OnBalanceChanged != null)
            {
                OnBalanceChanged(Balance);
            }
        }

        public bool Spend(int amount)
        {
            if (amount <= 0 || Balance < amount)
            {
                return false;
            }

            Balance -= amount;
            PlayerPrefs.SetInt(BalanceKey, Balance);
            PlayerPrefs.Save();

            if (OnBalanceChanged != null)
            {
                OnBalanceChanged(Balance);
            }

            return true;
        }

        /// <summary>
        /// Награда за место. Чем выше место, тем жирнее куш.
        /// </summary>
        public static int RewardForPlacement(int place, int totalPlayers)
        {
            if (totalPlayers < 1)
            {
                totalPlayers = 10;
            }

            if (place < 1)
            {
                place = totalPlayers;
            }

            if (place > totalPlayers)
            {
                place = totalPlayers;
            }

            switch (place)
            {
                case 1: return 300;
                case 2: return 220;
                case 3: return 160;
                case 4: return 120;
                case 5: return 90;
                default:
                    if (place <= 10)
                    {
                        return 60;
                    }
                    return 25;
            }
        }

        /// <summary>
        /// Вызывается из экрана результата. Возвращает сколько начислено.
        /// </summary>
        public int AwardMatch(int place, int totalPlayers)
        {
            MatchesPlayed++;
            PlayerPrefs.SetInt(MatchesKey, MatchesPlayed);

            if (place == 1)
            {
                Wins++;
                PlayerPrefs.SetInt(WinsKey, Wins);
            }

            int reward = RewardForPlacement(place, totalPlayers);
            Add(reward);
            return reward;
        }

        public void GrantDebugCoins(int amount)
        {
            Add(amount);
        }
    }
}
