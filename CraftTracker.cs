using BepInEx;
using UnityEngine;

namespace CraftTracker
{
    [BepInPlugin("com.Japa.graveyardkeeper.crafttracker", "Craft Tracker", "0.1.0")]
    public class CraftTrackerPlugin : BaseUnityPlugin
    {
        private bool _show = true;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F8))
            {
                _show = !_show;
            }
        }

        private void OnGUI()
        {
            if (!_show)
                return;

            GUI.Box(new Rect(20, 20, 220, 80), "Craft Tracker");
            GUI.Label(new Rect(35, 50, 180, 20), "Mod loaded successfully");
        }
    }
}