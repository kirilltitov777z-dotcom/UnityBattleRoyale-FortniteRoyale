using UnityEngine;
using UnityPUBG.Scripts.Logic;

namespace UnityPUBG.Scripts.Fortnite
{
    /// <summary>
    /// Поднимает систему без правки сцен: автоматически стартует после загрузки любой сцены.
    /// </summary>
    public class FortniteBootstrap : MonoBehaviour
    {
        private const string RootName = "FortniteUpgradeSystem";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (GameObject.Find(RootName) != null)
            {
                return;
            }

            var root = new GameObject(RootName);
            root.AddComponent<EcoWallet>();
            root.AddComponent<FortniteUI>();
            root.AddComponent<FortniteBootstrap>();
            DontDestroyOnLoad(root);
        }

        private void Start()
        {
            FortniteControls.Apply();
            InvokeRepeating("RefreshCosmetics", 1.5f, 2f);
        }

        /// <summary>
        /// Подхватываем скин на заспавненном игроке и на свежем оружии.
        /// </summary>
        private void RefreshCosmetics()
        {
            if (EntityManager.Instance == null)
            {
                return;
            }

            Player myPlayer = EntityManager.Instance.MyPlayer;
            if (myPlayer == null)
            {
                return;
            }

            FortniteSkins.ApplyAll(myPlayer.gameObject);
        }
    }
}
