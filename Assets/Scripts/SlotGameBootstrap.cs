using UnityEngine;

namespace SlotMachineGame
{
    public static class SlotGameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateSlotGame()
        {
            if (Object.FindObjectOfType<SlotMachineController>() != null)
            {
                return;
            }

            GameObject gameObject = new GameObject("Slot Machine Controller");
            gameObject.AddComponent<SlotMachineController>();
        }
    }
}
