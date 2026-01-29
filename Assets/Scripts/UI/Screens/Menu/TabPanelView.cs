using System;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Screens.Menu
{
    public class TabPanelView : MonoBehaviour
    {
        [SerializeField] private TabView _tabPrefab;
        [SerializeField] private ToggleGroup _toggleGroup;

        public void AddTab(string label, Action action)
        {
            var tab = Instantiate(_tabPrefab,transform);
            tab.SetToggleGroup(_toggleGroup);
            tab.SetLabel(label);

            tab.OnTrigger += action;
        }
    }
}